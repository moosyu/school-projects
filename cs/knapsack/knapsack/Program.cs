const int MAXIMUM_CARGO_SPACE = 5;

Item[] items = [new (1, 6), new (2, 10), new (3, 12)];

// the ints are the max value at that weight
int[] weights = new int[MAXIMUM_CARGO_SPACE + 1];

foreach (Item item in items) {
    for (int i = MAXIMUM_CARGO_SPACE; i >= item.Weight; i--) {
        weights[i] = Math.Max(weights[i], item.Profit + weights[i - item.Weight]);
    }
}

Console.WriteLine(weights[MAXIMUM_CARGO_SPACE]);

record Item(int Weight, int Profit);