int[] data = { 8, 2, 5, 3, 9, 4, 7, 6, 1 };

QuickSort(data, 0, data.Length - 1);

Console.WriteLine(string.Join(", ", data));

void QuickSort(int[] data, int startIndex, int endIndex) {
    if (endIndex <= startIndex) {
        return;
    }

    int pivotIndex = Partition(data, startIndex, endIndex);
    QuickSort(data, startIndex, pivotIndex - 1);
    QuickSort(data, pivotIndex + 1, endIndex);
}

int Partition(int[] data, int startIndex, int endIndex) {
    int pivotValue = data[endIndex];
    int i = startIndex - 1;
    int temp;

    for (int j = startIndex; j <= endIndex - 1; j++) {
        if (data[j] < pivotValue) {
            i++;
            temp = data[i];
            data[i] = data[j];
            data[j] = temp;
        }
    }
    i++;

    temp = data[i];
    data[i] = data[endIndex];
    data[endIndex] = temp;

    // location of pivot
    return i;
}