const int TOTAL_CAPACITY = 3;
Item[] items = [new Item(2, 1), new Item(1, 1)];
int itemCount = items.Length;

// int = value
Dictionary<(int ItemIndex, int RemainingCapacity), int> memo = [];

Console.WriteLine(FindMaxValue(0, TOTAL_CAPACITY));

int FindMaxValue(int itemIndex, int remainingCapacity) {
    // base case (no more items to consider)
    if (itemIndex == items.Length)
        return 0;

    (int ItemIndex, int RemainingCapacity) currentStoredPosition = new (itemIndex, remainingCapacity);

    if (memo.TryGetValue(currentStoredPosition, out int value)) {
        return value;
    }

    int takenValue = 0;
    int currentWeight = items[itemIndex].Weight;

    if (currentWeight <= remainingCapacity) {
        takenValue = items[itemIndex].Value + FindMaxValue(itemIndex, remainingCapacity - currentWeight);
    }

    int skipValue = FindMaxValue(itemIndex + 1, remainingCapacity);

    int bestValue = Math.Max(takenValue, skipValue);
    memo.Add(currentStoredPosition, bestValue);

    return bestValue;
}

record Item(int Weight, int Value);
