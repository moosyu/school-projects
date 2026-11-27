static bool DoSomethingInitial(string a) {
    string b = "";

    for (int i = (a.Length - 1); i > 0; i--) {
        b += a[i];
    }

    for (int k = 0; k < a.Length - 1; k++) {
        if (a[k] != b[k]) {
            return false;
        }
    }

    return true;
}

static bool DoSomethingFinal(string a) {
    if (a.Length < 2) {
        return false;
    }

    for (int i = 0; i < (a.Length / 2); i++) {
        if (a[i] != a[a.Length - 1 - i]) {
            return false;
        }
    }

    return true;
}

// positions start with 0,0 in the bottom left. if size 4 top right would be 3,3
static int calculateKnightMoves(int boardSize, Coordinate startingPosition, Coordinate endingPosition) {
    if (boardSize < 4 || boardSize > 100) {
        throw new Exception("Error! The board size is out of the bounds 4 to 100 inclusive");
    }

    if (!validCoordinate(boardSize, startingPosition)) {
        throw new Exception("Error! The starting position doesn't exist on the board!");
    }

    if (!validCoordinate(boardSize, endingPosition)) {
        throw new Exception("Error! The ending position doesn't exist on the board!");
    }

    if (startingPosition == endingPosition) {
        return 0;
    }

    // bfs
    HashSet<Coordinate> visitedPositions = [];
    Queue<(Coordinate position, int distance)> queue = [];
    Coordinate[] knightMoveOffsets = [new(-1, 2), new(-2, 1), new(-1, -2), new(-2, -1), new(1, 2), new(2, 1), new(1, -2), new(2, -1)];

    queue.Enqueue((startingPosition, 0));

    while (queue.Count > 0) {
        (Coordinate position, int distance) = queue.Dequeue();

        foreach (Coordinate offset in knightMoveOffsets) {
            Coordinate possibleCoordinate = new (position.X + offset.X, position.Y + offset.Y);

            // add returns false if its already present (already visited)
            if (!validCoordinate(boardSize, possibleCoordinate) || !visitedPositions.Add(possibleCoordinate)) {
                continue;
            }

            if (possibleCoordinate == endingPosition) {
                return distance + 1;
            }

            queue.Enqueue((possibleCoordinate, distance + 1));
        }
    }

    throw new Exception("Error! A path couldn't be found!");
}

static bool validCoordinate(int boardSize, Coordinate coordinate) {
    return coordinate.X <= boardSize
            && coordinate.X > 0
            && coordinate.Y <= boardSize
            && coordinate.Y > 0;
}

Console.WriteLine(maxProfit([new(4, 5), new(3, 2), new(1, 2), new(3, 4), new(2, 3)], 5));

// 0/1 knapsack, O(I * W)
static int maxProfit(BagItem[] items, int maxWeight) {
    if (items.Length == 0) {
        throw new Exception("Error! Your bag is empty!");
    }

    if (maxWeight == 0) {
        throw new Exception("Error! Your max weight is 0!");
    }

    int[] values = new int[maxWeight + 1];

    foreach (BagItem currentItem in items) {
        // for every item, go backwards until the item can no longer fit, seeing
        // whether weight can be improved
        for (int capacity = maxWeight; capacity >= currentItem.Weight; capacity--) {
            values[capacity] = Math.Max(values[capacity], currentItem.Value + values[capacity - currentItem.Weight]);
        }
    }

    return values[maxWeight];
}

record BagItem(int Weight, int Value);
record Coordinate(int X, int Y);