using PolylinerNet;
using StravaStats.Helper;
using StravaStats.Services;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StravaStats.Model
{
    public class Graph : IPostLoad, IBeforeSave
    {
        [Key]
        public long GraphId { get; set; }

        [NotMapped]
        public Dictionary<EdgeKey, Edge> Edges { get; set; } = [];

        [NotMapped]
        public Dictionary<Coordinate, List<Coordinate>> AdjacencyList { get; set; } = [];

        [NotMapped]
        public Dictionary<Coordinate, Coordinate> Nodes { get; set; } = [];

        public Metrics AllMetrics { get; set; } = new();

        public Metrics UphillMetrics { get; set; } = new();

        public Metrics DownhillMetrics { get; set; } = new();

        public MetricSummary Distance { get; set; } = new();

        public MetricSummary ActiveTime { get; set; } = new();

        public MetricSummary TotalTime { get; set; } = new();

        public List<Edge> EdgesToSerialize { get; set; } = [];

        public List<string> CitiesPassed { get; set; } = [];

        public List<string> RegionsPassed { get; set; } = [];

        public void OnLoaded()
        {
            Edges = new Dictionary<EdgeKey, Edge>(EdgesToSerialize.Count);
            foreach (var edge in EdgesToSerialize)
            {
                Edges[edge.EdgeKey] = edge;
            }

            EdgesToSerialize = null;

            RebuildGraphIndexes();
        }

        public void OnSaving()
        {
            EdgesToSerialize = new List<Edge>(Edges.Values);
        }

        public void RebuildGraphIndexes()
        {
            AdjacencyList = new Dictionary<Coordinate, List<Coordinate>>();
            Nodes = new Dictionary<Coordinate, Coordinate>();

            foreach (var edge in Edges.Values)
            {
                var startKey = edge.EdgeKey.StartNodeKey;
                var endKey = edge.EdgeKey.EndNodeKey;

                // Ensure nodes exist
                if (!Nodes.ContainsKey(startKey)) Nodes[startKey] = new Coordinate(startKey.Latitude, startKey.Longitude);
                if (!Nodes.ContainsKey(endKey)) Nodes[endKey] = new Coordinate(endKey.Latitude, endKey.Longitude);

                // Rebuild AdjacencyList
                if (!AdjacencyList.TryGetValue(startKey, out var startList))
                {
                    startList = [];
                    AdjacencyList[startKey] = startList;
                }
                startList.Add(endKey);

                if (!AdjacencyList.TryGetValue(endKey, out var endList))
                {
                    endList = [];
                    AdjacencyList[endKey] = endList;
                }
                endList.Add(startKey);
            }
        }

        public Graph() { }

        public Graph(List<Graph> graphs)
        {
            foreach (var graph in graphs)
            {
                if (graph is null)
                    continue;

                foreach (var node in graph.Nodes)
                {
                    AddNode(node.Value);
                }
                foreach (var edge in graph.Edges)
                {
                    Edge e = AddEdge(edge.Value.EdgeKey.StartNodeKey, edge.Value.EdgeKey.EndNodeKey);
                    AllMetrics.AddMetrics(edge.Value.AllMetrics);
                    UphillMetrics.AddMetrics(edge.Value.UphillMetrics);
                    DownhillMetrics.AddMetrics(edge.Value.DownhillMetrics);
                    e?.AddEdge(edge.Value);
                }
                Distance.AddMetric(graph.Distance);
                ActiveTime.AddMetric(graph.ActiveTime);
                TotalTime.AddMetric(graph.TotalTime);
                CitiesPassed = CitiesPassed.Union(graph.CitiesPassed).ToList();
                RegionsPassed = RegionsPassed.Union(graph.RegionsPassed).ToList();
            }
        }

        public Graph(Activity activity)
        {
            var configiration = AppData.GetService<IConfiguration>();
            double maxNodeDistance = double.Parse(configiration["MaxNodeDistance"] ?? "20");
            var valhallaResponse = activity.ValhallaTraceResponse;
            if (valhallaResponse is null)
                return;

            foreach (var node in valhallaResponse.NodeCoords)
            {
                AddNode(new Coordinate(node.Latitude, node.Longitude));
            }

            foreach (var edge in valhallaResponse.Edges)
            {
                var crossedNodes = valhallaResponse.NodeCoords.Skip(edge.BeginShapeIndex).Take(edge.EndShapeIndex - edge.BeginShapeIndex + 1).ToList();

                for (int i = 1; i < crossedNodes.Count; i++)
                {
                    var startNodeKey = GetNodeKey(crossedNodes[i - 1]);
                    var endNodeKey = GetNodeKey(crossedNodes[i]);

                    var startNode = Nodes[startNodeKey];
                    var endNode = Nodes[endNodeKey];

                    double nodeDistance = GeoUtils.CalculateDistance(startNode, endNode);

                    if (nodeDistance < maxNodeDistance)
                    {
                        AddEdge(startNode, endNode);
                    }
                    else
                    {
                        int subDevisionCount = (int)Math.Ceiling(nodeDistance / maxNodeDistance);
                        double step = 1.0 / subDevisionCount;
                        var currentNode = startNode;

                        for (int j = 1; j < subDevisionCount; j++)
                        {
                            var newNode = GeoUtils.Interpolate(startNode, endNode, step * j);

                            AddNode(newNode);

                            AddEdge(currentNode, newNode);
                            currentNode = newNode;
                        }

                        AddEdge(currentNode, endNode);
                    }
                }
            }

            PopulateGraph(activity);
        }

        private void PopulateGraph(Activity activity)
        {
            for (int i = 1; i < activity.TrackingPoints.Count; i++)
            {
                var point = activity.TrackingPoints[i];

                var closestEdge = GetClosestEdge(point.Latitude, point.Longitude, Nodes);
                if (closestEdge is null)
                    continue;

                closestEdge.AddDataPoint(point);
                closestEdge.ActivityIds.Add(activity.ActivityHeader.Id);
            }
            Distance.AddValue(activity.ActivityHeader.Distance.GetValueOrDefault());
            ActiveTime.AddValue(activity.ActivityHeader.MovingTime.GetValueOrDefault());
            TotalTime.AddValue(activity.ActivityHeader.ElapsedTime.GetValueOrDefault());
            CleanGraph();
        }

        private void CleanGraph()
        {
            // Removes edges with no data
            foreach (var edge in Edges)
            {
                if (edge.Value.ActivityIds.Count == 0)
                {
                    RemoveEdge(edge.Value);
                }
            }
        }

        private void RemoveEdge(Edge edge)
        {
            // Remove references from QuadTree, Edge list and Edgeless nodes left behind
            Edges.Remove(edge.EdgeKey);

            bool startNodeHasEdges = Edges.Any(keyValuePair => keyValuePair.Key.EndNodeKey == edge.EdgeKey.StartNodeKey || keyValuePair.Key.StartNodeKey == edge.EdgeKey.StartNodeKey);
            if (!startNodeHasEdges)
                Nodes.Remove(edge.EdgeKey.StartNodeKey);

            bool endNodeHasEdges = Edges.Any(keyValuePair => keyValuePair.Key.EndNodeKey == edge.EdgeKey.EndNodeKey || keyValuePair.Key.StartNodeKey == edge.EdgeKey.EndNodeKey);
            if (!endNodeHasEdges)
                Nodes.Remove(edge.EdgeKey.EndNodeKey);
        }

        public void AddNode(Coordinate node)
        {
            if (Nodes.ContainsKey(node))
                return;
            Nodes.Add(node, node);
        }

        public Edge? AddEdge(Coordinate startNodeKey, Coordinate endNodeKey)
        {
            EdgeKey edgeKey = new(startNodeKey, endNodeKey);
            if (Edges.ContainsKey(edgeKey))
                return GetEdge(edgeKey);

            var edge = new Edge()
            {
                EdgeKey = new(startNodeKey, endNodeKey)
            };

            Edges.Add(edgeKey, edge);

            if (AdjacencyList.ContainsKey(startNodeKey))
                AdjacencyList[startNodeKey].Add(endNodeKey);
            else
                AdjacencyList.Add(startNodeKey, new List<Coordinate> { endNodeKey });

            if (AdjacencyList.ContainsKey(endNodeKey))
                AdjacencyList[endNodeKey].Add(startNodeKey);
            else
                AdjacencyList.Add(endNodeKey, new List<Coordinate> { startNodeKey });

            return edge;
        }

        public Edge? GetEdge(Coordinate nodeA, Coordinate nodeB)
        {
            EdgeKey edgeKey = new(nodeA, nodeB);
            return GetEdge(edgeKey);
        }

        public Edge? GetEdge(EdgeKey edgeKey)
        {
            if (Edges.ContainsKey(edgeKey))
                return Edges[edgeKey];
            else
                return null;
        }

        public Edge? FindEdge(double lat, double lon)
        {
            return GetClosestEdge(lat, lon, Nodes);
        }

        public Edge? GetClosestEdge(double lat, double lon, Dictionary<Coordinate, Coordinate> nodes)
        {

            return Edges
                .OrderBy(e => e.Value.DistanceToPoint(new Coordinate(lat, lon), nodes))
                .FirstOrDefault().Value;
        }

        private Coordinate GetNodeKey(PolylinePoint node)
        {
            return new(node.Latitude, node.Longitude);
        }

        public void CalculateCitiesPassed()
        {
            var citiesService = AppData.GetService<RegionService>();
            const int minNodesPerCity = 10;
            Dictionary<string, int> cityCount = [];
            foreach (var node in Nodes)
            {
                var city = citiesService.GetCityByCoordinates(node.Key.Latitude, node.Key.Longitude);
                if (city is null)
                    continue;

                if (cityCount.ContainsKey(city.Value.Item1.Id))
                {
                    cityCount[city.Value.Item1.Id]++;
                }
                else
                {
                    cityCount.Add(city.Value.Item1.Id, 1);
                }
            }
            foreach (var city in cityCount)
            {
                if (city.Value > minNodesPerCity)
                {
                    CitiesPassed.Add(city.Key);
                    string? regionId = citiesService.GetCity(city.Key)?.ParentId;
                    if (string.IsNullOrWhiteSpace(regionId))
                        continue;
                    if (RegionsPassed.Contains(regionId))
                        continue;
                    RegionsPassed.Add(regionId);
                }
            }
        }
    }
}
