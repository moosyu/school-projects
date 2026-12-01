const int GRID_SIZE = 8;

Coordinate[] directions = [new (-2, -1), new (-2, 1), new (-1, 2), new (1, 2), new (2, 1), new (2, -1), new (1, -2), new (-1, -2)];

Queue<Coordinate> queue = [];
// int is the step count to reach the coordinate from starting position
Dictionary<Coordinate, int> visited = [];

Coordinate startingPosition = new (0, 0);
Coordinate endingPosition = new (GRID_SIZE - 1, GRID_SIZE - 1);

queue.Enqueue(startingPosition);
visited.Add(startingPosition, 0);

while (queue.Count > 0) {
    Coordinate queuedCoordinate = queue.Dequeue();

    foreach (Coordinate direction in directions) {
        if (!visited.TryGetValue(queuedCoordinate, out int previousSteps)) {
            throw new Exception("A coordinate was dequeued without being added to visited!");
        }

        Coordinate currentCoordinate = new (queuedCoordinate.X + direction.X, queuedCoordinate.Y + direction.Y);

        if (currentCoordinate == endingPosition) {
            Console.WriteLine($"It requires {previousSteps + 1} moves to get from the starting position to the ending position.");
            return;
        }

        if (!visited.ContainsKey(currentCoordinate) && currentCoordinate.IsValidCoordinate(GRID_SIZE)) {
            queue.Enqueue(currentCoordinate);
            visited.Add(currentCoordinate, previousSteps + 1);
        }
    }
}

record Coordinate(int X, int Y) {
    public bool IsValidCoordinate(int gridSize) {
        return X >= 0 && Y >= 0 && X < gridSize && Y < gridSize;
    }
};