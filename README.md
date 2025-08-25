# Paths 

## About

TBD.

## Usage

### Compiling the C Code

#### Windows

If on Windows, there are several options, including WSL, but [I used MinGW](https://code.visualstudio.com/docs/cpp/config-mingw).

To install the toolchain (requires MinGW and MSYS2): `pacman -S --needed base-devel mingw-w64-ucrt-x86_64-toolchain`

To load the terminal, be sure to use exactly the right option (in my case, it was `MSYS2 UCRT64`).

Then:

```bash
Darren@DESKTOP-7S8VUFN UCRT64 /d/testing/work/dm/paths
$ make windows
gcc -shared -o dijkstra.dll dijkstra.c
```

#### Linux

Install the build-essential package:

```bash
sudo apt-get update
sudo apt-get install -y build-essential
```

Then, you can compile the C code using the following command:

```bash
make linux
```

### Running the Server

...

### Compiling for WASM

...

#### Ahead-of-Time (AOT) Compilation

```xml
<PropertyGroup>
  <!-- ... other properties -->
  <RunAOTCompilation>true</RunAOTCompilation>
</PropertyGroup>
```
