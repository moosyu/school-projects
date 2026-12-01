// just making sure i have this in the bag
int[] array = { 0, 5, 6, 3, 1, 4 };

MergeSort(array);

Console.WriteLine(string.Join(", ", array));

void MergeSort(int[] array) {
    if (array.Length <= 1) {
        return;
    }
    
    int middle = array.Length / 2;
    int right = array.Length - middle;
    int[] leftArray = new int[middle];
    int[] rightArray = new int[right];

    for (int i = 0; i < array.Length; i++) {
        if (i < middle) {
            leftArray[i] = array[i];
        } else {
            rightArray[i - middle] = array[i];
        }
    }

    MergeSort(leftArray);
    MergeSort(rightArray);

    Merge(leftArray, rightArray, array);
}

void Merge(int[] leftArray, int[] rightArray, int[] array) {
    int left = leftArray.Length;
    int right = rightArray.Length;
    int i = 0;
    int l = 0;
    int r = 0;

    while (l < left && r < right) {
        if (leftArray[l] < rightArray[r]) {
            array[i] = leftArray[l];
            l++;
        } else {
            array[i] = rightArray[r];
            r++;
        }
        i++;
    }

    while (l < left) {
        array[i] = leftArray[l];
        l++;
        i++;
    }

    while (r < right) {
        array[i] = rightArray[r];
        r++;
        i++;
    }
}