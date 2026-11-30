// idk if ive done this before but i certainly forgot

int[] data = { 9, 1, 8, 2, 7, 3, 6, 4, 5 };

SelectionSort(data);

Console.WriteLine(string.Join(", ", data));

static void SelectionSort(int[] data) {
    for (int i = 0; i < data.Length; i++) {
        int minIndex = i;

        for (int j = i; j < data.Length; j++) {
            if (data[j] < data[minIndex]) {
                minIndex = j;
            }
        }

        if (minIndex != i) {
            int temp = data[i];
            data[i] = data[minIndex];
            data[minIndex] = temp;
        }
    }
}