//*****************************************************************************
//** 2492. Minimum Score of a Path Between Two Cities               leetcode **
//*****************************************************************************

/*
int minScore(int n, int** roads, int roadsSize, int* roadsColSize)
{
    int i;
    int retVal = 1000000000;
    int changed = 1;

    int* connected = (int*)calloc(n + 1, sizeof(int));

    connected[1] = 1;

    while (changed)
    {
        changed = 0;

        for (i = 0; i < roadsSize; i++)
        {
            int a = roads[i][0];
            int b = roads[i][1];

            if (connected[a] && !connected[b])
            {
                connected[b] = 1;
                changed = 1;
            }
            else if (connected[b] && !connected[a])
            {
                connected[a] = 1;
                changed = 1;
            }
        }
    }

    for (i = 0; i < roadsSize; i++)
    {
        int a = roads[i][0];
        int b = roads[i][1];
        int distance = roads[i][2];

        if (connected[a] || connected[b])
        {
            if (distance < retVal)
            {
                retVal = distance;
            }
        }
    }

    free(connected);

    return retVal;
}
*/
int minScore(int n, int** roads, int roadsSize, int* roadsColSize)
{
    int i;
    int retVal = 1000000000;

    int* degree = (int*)calloc(n + 1, sizeof(int));
    int* index = (int*)calloc(n + 1, sizeof(int));
    int* visited = (int*)calloc(n + 1, sizeof(int));
    int* queue = (int*)malloc((n + 1) * sizeof(int));

    for (i = 0; i < roadsSize; i++)
    {
        degree[roads[i][0]]++;
        degree[roads[i][1]]++;
    }

    int** neighbors = (int**)malloc((n + 1) * sizeof(int*));
    int** distances = (int**)malloc((n + 1) * sizeof(int*));

    for (i = 1; i <= n; i++)
    {
        neighbors[i] = (int*)malloc(degree[i] * sizeof(int));
        distances[i] = (int*)malloc(degree[i] * sizeof(int));
    }

    for (i = 0; i < roadsSize; i++)
    {
        int a = roads[i][0];
        int b = roads[i][1];
        int d = roads[i][2];

        neighbors[a][index[a]] = b;
        distances[a][index[a]] = d;
        index[a]++;

        neighbors[b][index[b]] = a;
        distances[b][index[b]] = d;
        index[b]++;
    }

    int front = 0;
    int back = 0;

    queue[back++] = 1;
    visited[1] = 1;

    while (front < back)
    {
        int city = queue[front++];

        for (i = 0; i < degree[city]; i++)
        {
            int next = neighbors[city][i];
            int dist = distances[city][i];

            if (dist < retVal)
            {
                retVal = dist;
            }

            if (!visited[next])
            {
                visited[next] = 1;
                queue[back++] = next;
            }
        }
    }

    for (i = 1; i <= n; i++)
    {
        free(neighbors[i]);
        free(distances[i]);
    }

    free(neighbors);
    free(distances);
    free(degree);
    free(index);
    free(visited);
    free(queue);

    return retVal;
}