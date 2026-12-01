int[] input = [9, 5, 3, 7, 6];
MergeSort(input);

Console.WriteLine(string.Join(", ", input));

void MergeSort(int[] input) {
    if (input.Length <= 1) {
        return;
    }

    int leftSize = input.Length / 2;
    int rightSize = input.Length - leftSize;
    int[] leftArray = new int[leftSize];
    int[] rightArray = new int[rightSize];

    for (int i = 0; i < input.Length; i++) {
        if (i < leftSize) {
            leftArray[i] = input[i];
        } else {
            rightArray[i - leftSize] = input[i];
        }
    }

    MergeSort(leftArray);
    MergeSort(rightArray);
    
    Merge(leftArray, rightArray, input, leftSize, rightSize);
}

void Merge(int[] leftArray, int[] rightArray, int[] input, int leftSize, int rightSize) {
    int i = 0;
    int l = 0;
    int r = 0;

    while (l < leftSize && r < rightSize) {
        if (leftArray[l] < rightArray[r]) {
            input[i] = leftArray[l];
            l++;
        } else {
            input[i] = rightArray[r];
            r++;
        }

        i++;
    }

    while (r < rightSize) {
        input[i] = rightArray[r];

        r++;
        i++;
    }

    while (l < leftSize) {
        input[i] = leftArray[l];

        l++;
        i++;
    }
}