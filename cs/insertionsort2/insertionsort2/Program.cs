int[] data = { 6, 1, 7, 4, 2, 9, 8, 5, 3 };

InsertionSort(data);

Console.WriteLine(string.Join(", ", data));

void InsertionSort(int[] data) {
    for (int i = 1; i < data.Length; i++) {
        int currentValue = data[i];
        int j = i - 1;

        while (j >= 0 && data[j] > currentValue) {
            data[j + 1] = data[j];
            j--;
        }

        data[j + 1] = currentValue;
    }
}