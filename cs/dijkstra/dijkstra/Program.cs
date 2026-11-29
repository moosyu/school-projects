int[,] grid = {{ 4, 9, 7, 7, 4 }, { 8, 9, 4, 5, 7 }, { 6, 6, 4, 9, 9 }, { 7, 8, 8, 8, 6 }, {5, 5, 6, 5, 5}};
// both axes are the same length ([,])
int height = grid.GetLength(0);
int width = grid.GetLength(1);

Console.WriteLine(FindCheapestPath(grid, new Coordinate(0, height - 1), new Coordinate(width - 1, 0)));

// returns the price
int FindCheapestPath(int[,] grid, Coordinate startPosition, Coordinate endPosition) {
    Coordinate[] offsets = [new(-1, 0), new(1, 0) ,new(0, -1), new(0, 1)];
    Dictionary<Coordinate, int> distances = [];
    PriorityQueue<(Coordinate position, int price), int> queue = new();
    
    int startPrice = grid[startPosition.Y, startPosition.X];
 
    distances[startPosition] = startPrice;
    queue.Enqueue((startPosition, startPrice), startPrice);

    while (queue.Count > 0) {
        (Coordinate current, int currentPrice) = queue.Dequeue();

        // in case its been updated since it was queued up (so the path length will be shorter)
        if (currentPrice != distances[current]) {
            continue;
        }

        if (current == endPosition) {
            return currentPrice;
        }

        foreach (Coordinate offset in offsets) {
            Coordinate next = new(current.X + offset.X, current.Y + offset.Y);

            if (!next.IsValidPosition(width, height)) {
                continue;
            }

            int newPrice = currentPrice + grid[next.Y, next.X];

            if (!distances.TryGetValue(next, out int oldPrice) || newPrice < oldPrice) {
                distances[next] = newPrice;
                queue.Enqueue((next, newPrice), newPrice);
            }
        }
    }

    throw new Exception("No valid path found!");
}


record Coordinate(int X, int Y) {
    public bool IsValidPosition(int width, int height) {
        return X >= 0 && X < width && Y >= 0 && Y < height;
    }
}