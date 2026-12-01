// 0 is "empty"
int[,] initialGrid = { { 1, 3, 6 }, { 5, 0, 2 }, { 4, 7, 8 } };
int[,] targetGrid = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 0 } };
Coordinate[] cardinalDirections = [new (-1, 0), new (1, 0), new (0, 1), new (0, -1)];

Console.WriteLine(FindLeastSteps(initialGrid, targetGrid));

int FindLeastSteps(int[,] initialGrid, int[,] targetGrid) {
    int initialGridHeight = initialGrid.GetLength(0);
    int initialGridWidth = initialGrid.GetLength(1);

    if (initialGridHeight != targetGrid.GetLength(0)) {
        throw new Exception("Initial grid and target grid don't share the same height!");
    }

    if (initialGridWidth != targetGrid.GetLength(1)) {
        throw new Exception("Initial grid and target grid don't share the same width!");
    }

    Coordinate? startingEmptyPosition = null;

    bool gridsMatch = true;

    for (int i = 0; i < initialGridHeight; i++) {
        for (int k = 0; k < initialGridWidth; k++) {
            if (startingEmptyPosition == null || gridsMatch) {
                if (initialGrid[i, k] == 0) {
                    startingEmptyPosition = new(k, i);
                }

                if (initialGrid[i, k] != targetGrid[i, k]) {
                    gridsMatch = false;
                }
            } else {
                break;
            }
        }
    }

    if (gridsMatch) {
        return 0;
    }

    if (startingEmptyPosition == null) {
        throw new Exception("There were no empty spots in the provided grid!");
    }

    Queue<(int[,] grid, Coordinate emptyPosition, int steps)> queue = [];
    HashSet<string> checkedArrangements = [];
    queue.Enqueue((initialGrid, startingEmptyPosition, 0));
    checkedArrangements.Add(GetKey(initialGrid));

    while (queue.Count > 0) {
        (int[,] grid, Coordinate emptyPosition, int steps) = queue.Dequeue();

        foreach (Coordinate direction in cardinalDirections) {
            // the empty spot is the one moving, not its surroundings
            // surroundings just move with it
            Coordinate movedEmptyCoordinate = new (emptyPosition.X + direction.X, emptyPosition.Y + direction.Y);

            if (movedEmptyCoordinate.IsValidMove(initialGridWidth, initialGridHeight)) {
                int[,] newGrid = new int[initialGridHeight, initialGridWidth];
                bool matchesTarget = true;

                for (int i = 0; i < initialGridHeight; i++) {
                    for (int k = 0; k < initialGridWidth; k++) {
                        if (movedEmptyCoordinate.X == k && movedEmptyCoordinate.Y == i) {
                            newGrid[i, k] = 0;
                        } else if (emptyPosition.X == k && emptyPosition.Y == i) {
                            // previous empty position is the new position of the square the new empty position swapped with
                            newGrid[i, k] = grid[movedEmptyCoordinate.Y, movedEmptyCoordinate.X];
                        } else {
                            newGrid[i, k] = grid[i, k];
                        }

                        if (newGrid[i, k] != targetGrid[i, k]) {
                            matchesTarget = false;
                        }
                    }
                }

                if (matchesTarget) {
                    return steps + 1;
                }

                if (!checkedArrangements.Add(GetKey(newGrid))) {
                    continue;
                }

                queue.Enqueue((newGrid, movedEmptyCoordinate, steps + 1));
            }
        }
    }

    throw new Exception("The target grid couldn't be found!");
}

// multidimensional arrays cant be relaibly compared with == so it should be converted to a key
// didnt know this chathew gpt had to tell me
string GetKey(int[,] grid) {
    return string.Join(",", grid.Cast<int>());
}

record Coordinate(int X, int Y) {
    public bool IsValidMove(int width, int height) {
        return X >= 0 && X < width && Y >= 0 && Y < height;
    }
}