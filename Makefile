.PHONY: windows linux run release test


windows:
	gcc -shared -o dijkstra.dll dijkstra.c

linux:
	gcc -shared -fPIC -o dijkstra.so dijkstra.c




SERVER_PROJ = Server/Server.fsproj


run:
	dotnet run --project $(SERVER_PROJ)

release:
	dotnet publish --project $(SERVER_PROJ) -c Release



ROW1=[0, 4, 0, 0, 0, 0, 0, 8, 0],
ROW2=[4, 0, 8, 0, 0, 0, 0, 11, 0],
ROW3=[0, 8, 0, 7, 0, 4, 0, 0, 2],
ROW4=[0, 0, 7, 0, 9, 14, 0, 0, 0],
ROW5=[0, 0, 0, 9, 0, 10, 0, 0, 0],
ROW6=[0, 0, 4, 14, 10, 0, 2, 0, 0],
ROW7=[0, 0, 0, 0, 0, 2, 0, 1, 6],
ROW8=[8, 11, 0, 0, 0, 0, 1, 0, 7],
ROW9=[0, 0, 2, 0, 0, 0, 6, 7, 0]



test:
	curl -X POST -H "Content-Type: application/json" -d \
		'{"AdjacencyMatrix": [$(ROW1), $(ROW2), $(ROW3), $(ROW4), $(ROW5), $(ROW6), $(ROW7), $(ROW8), $(ROW9)], "StartNode": 0, "EndNode": 4}' \
		http://localhost:5000/path

# Expected: {"shortestDistance": 21, "message": "Path found."}
