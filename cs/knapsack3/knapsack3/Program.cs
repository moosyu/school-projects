// making sure i remember how this dynamic programming business works (this is bounded knapsack)

const int MAX_WEIGHT = 3;

Item[] items = { new Item(4, 1), new Item(5, 2), new Item(1, 3) };

// index is weight, value is max value 
int[] dp = new int[MAX_WEIGHT + 1];

foreach (Item item in items) {
    for (int i = MAX_WEIGHT; i >= item.Weight; i--) {
        dp[i] = Math.Max(dp[i], dp[i - item.Weight] + item.Value);
    }
}

Console.WriteLine(dp[MAX_WEIGHT]);

record Item(int Weight, int Value);