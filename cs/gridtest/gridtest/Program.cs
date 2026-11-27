int width = 10, height = 5;
char[,] grid = new char[height, width];

// Fill with empty entries
for (int y = 0; y < height; y++)
    for (int x = 0; x < width; x++)
        grid[y, x] = '.';

// Replace entries when needed
grid[2, 3] = '#';
grid[0, 0] = '@';

// Display
for (int y = 0; y < height; y++) {
    for (int x = 0; x < width; x++)
        Console.Write(grid[y, x]);
    Console.WriteLine();
}