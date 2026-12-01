const int PASTRIES_REQUIRED = 11;
int[] boxes = [3, 5, 7];
// int is the current smallest amount of boxes required to fill such a space
int[] pastries = new int[PASTRIES_REQUIRED + 1];
Array.Fill(pastries, int.MaxValue);

pastries[0] = 0;

foreach (int space in boxes) {
    for (int i = space; i <= PASTRIES_REQUIRED; i++) {
        if (pastries[i - space] != int.MaxValue) {
            pastries[i] = Math.Min(pastries[i], pastries[i - space] + 1);
        }
    }
}

Console.WriteLine(pastries[PASTRIES_REQUIRED]);