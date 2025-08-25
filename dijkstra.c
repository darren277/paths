#include <stdio.h>
#include <stdlib.h>
#include <limits.h>

#if defined(_WIN32)
    #define API __declspec(dllexport)
#else
    #define API
#endif

// Helper function to find the vertex with the minimum distance
int minDistance(int dist[], int sptSet[], int V) {
    int min = INT_MAX, min_index;
    for (int v = 0; v < V; v++) {
        if (sptSet[v] == 0 && dist[v] <= min) {
            min = dist[v];
            min_index = v;
        }
    }
    return min_index;
}

// The core algorithm function that we will export
API int find_shortest_path(int* graph_flat, int V, int src, int dest) {
    int* dist = (int*)malloc(V * sizeof(int));
    int* sptSet = (int*)malloc(V * sizeof(int));

    for (int i = 0; i < V; i++) {
        dist[i] = INT_MAX;
        sptSet[i] = 0;
    }

    dist[src] = 0;

    for (int count = 0; count < V - 1; count++) {
        int u = minDistance(dist, sptSet, V);
        sptSet[u] = 1;

        for (int v = 0; v < V; v++) {
            int weight = *(graph_flat + u * V + v);
            if (!sptSet[v] && weight && dist[u] != INT_MAX && dist[u] + weight < dist[v]) {
                dist[v] = dist[u] + weight;
            }
        }
    }
    
    int result = dist[dest];
    free(dist);
    free(sptSet);

    return (result == INT_MAX) ? -1 : result; // Return -1 if no path exists
}
