//int[] input = [8, 5, 7, 4, 1, 2, 6, 3, 9];
//MergeSort(input);

//Console.WriteLine(string.Join(", ", input));

void MergeSort(int[] input) {
    if (input.Length <= 1) {
        return;
    }

    int middle = input.Length / 2;
    int[] leftArray = new int[middle];
    int[] rightArray = new int[input.Length - middle];

    for (int i = 0; i < input.Length; i++) {
        if (i < middle) {
            leftArray[i] = input[i];
        } else {
            rightArray[i - middle] = input[i];
        }
    }

    MergeSort(leftArray);
    MergeSort(rightArray);

    Merge(leftArray, rightArray, input);
}

void Merge(int[] leftArray, int[] rightArray, int[] input) {
    int leftSize = input.Length / 2;
    int rightSize = input.Length - leftSize;
    int i = 0;
    int l = 0;
    int r = 0;

    while (l < leftSize && r < rightSize) {
        if (leftArray[l] < rightArray[r]) {
            input[i] = leftArray[l];
            i++;
            l++;
        } else {
            input[i] = rightArray[r];
            i++;
            r++;
        }
    }

    while (l < leftSize) {
        input[i] = leftArray[l];
        i++;
        l++;
    }

    while (r < rightSize) {
        input[i] = rightArray[r];
        i++;
        r++;
    }
}

char[,] positions = {
    {'*', '*', '#', '*'},
    { '*', '#', '*', '*' },
    { '*', '*', '*', '#' },
    { '#', '*', '*', '*' }
};

Coordinate[] cardinalOffsets = [new Coordinate(1, 0), new Coordinate(-1, 0), new Coordinate(0, 1), new Coordinate(0, -1)];

//Console.WriteLine(CalculateShortestPath(positions));

int CalculateShortestPath(char[,] positions) {
    if (positions.Length == 0) {
        throw new Exception("Error! There are no positions!");
    }

    // both lengths are equal when using [,] so either length works
    int size = positions.GetLength(0);

    // top left is 0, 0
    Coordinate startPos = new(0, 0);

    if (!ValidPosition(startPos, positions, size)) {
        throw new Exception("Error! The starting position is invalid!");
    }

    Coordinate endPos = new(size - 1, size - 1);

    if (!ValidPosition(endPos, positions, size)) {
        throw new Exception("Error! The ending position is invalid!");
    }

    if (startPos == endPos) {
        return 0;
    }

    // includes walls so they don't get attempted to be tested
    HashSet<Coordinate> scannedPositions = [];
    Queue<(Coordinate coordinate, int distance)> queue = [];

    queue.Enqueue((startPos, 0));
    scannedPositions.Add(startPos);

    while (queue.Count > 0) {
        (Coordinate coordinate, int distance) = queue.Dequeue();

        foreach (Coordinate offset in cardinalOffsets) {
            Coordinate candidate = new(coordinate.X + offset.X, coordinate.Y + offset.Y);

            if (candidate == endPos) {
                return distance + 1;
            }

            if (scannedPositions.Add(candidate) && ValidPosition(candidate, positions, size)) {
                queue.Enqueue((candidate, distance + 1));
            }
        }
    }

    throw new Exception("A path wasn't able to be found!");
}

bool ValidPosition(Coordinate coordinate, char[,] positions, int size) {
    return coordinate.X >= 0 && coordinate.Y >= 0 && coordinate.X < size && coordinate.Y < size && positions[coordinate.X, coordinate.Y] != '#';
}

// gave up...
//Console.WriteLine(Pack(11, [3, 5, 7]));

//int Pack(int pastriesCount, int[] boxes) {
//    if (boxes.Length == 0) {
//        throw new Exception("There are no boxes!");
//    }

//    if (pastriesCount == 0) {
//        throw new Exception("The maximum amount of pastries is 0!");
//    }

//    MergeSort(boxes);

//    // the int is the steps
//    GridValue[,] grid = new GridValue[boxes.Length + 1, pastriesCount + 1];

//    for (int row = 0; row < grid.GetLength(0); row++) {
//        for (int column = 0; column < grid.GetLength(1); column++) {
//            if (row == 0) {
//                grid[row, column] = new(0, 0);
//            } else {
//                int currentBoxSize = boxes[row - 1];
//                GridValue above = grid[row - 1, column];

//                if (above.Co)
//                grid[row, column] = above;

//            }
//        }
//    }

//    return 0;
//}

//record GridValue(int Count, int Value);

Console.WriteLine(PackFixed(11, [3, 5, 7]));

int PackFixed(int pastriesCount, int[] boxes) {
    int[] pathCounts = new int[pastriesCount + 1];

    for (int i = 0; i <= pastriesCount; i++) {
        pathCounts[i] = int.MaxValue;
    }

    pathCounts[0] = 0;

    foreach (int box in boxes) {
        for (int i = box; i <= pastriesCount; i++) {
            if (pathCounts[i - box] != int.MaxValue) {
                pathCounts[i] = Math.Min(pathCounts[i], pathCounts[i - box] + 1);
            }
        }
    }

    if (pathCounts[pastriesCount] == int.MaxValue) {
        throw new Exception("Error! An arrangement couldn't be found!");
    }

    return pathCounts[pastriesCount];
}

record Coordinate(int X, int Y);