# Advance engine

A command-line engine for Advance, a chess-like game played on a 9×9 board. You give it a board and a player. It picks one move for that player and writes the new board to a file.

The game rules are in [the assignment specification](docs/specification.pdf).

## Requirements

- [.NET SDK 11](https://dotnet.microsoft.com/download)

## Run the engine

Pass the player to move, the board file to read, and the file to write the new board to:

```sh
dotnet run -- white board.txt result.txt
```

The player is `white` or `black`. To print the engine's name instead, pass `name` with no other arguments:

```sh
dotnet run -- name
```

The program exits with `0` on success. On bad arguments or an invalid board file, it prints `Error:` and a message to standard error, then exits with `1`.

## Board file format

A board file has 9 lines of 9 characters. Upper case letters are white pieces, and lower case letters are black pieces.

| Character | Piece    | Value |
| --------- | -------- | ----- |
| `Z` `z`   | Zombie   | 1     |
| `B` `b`   | Builder  | 2     |
| `J` `j`   | Jester   | 3     |
| `M` `m`   | Miner    | 4     |
| `S` `s`   | Sentinel | 5     |
| `C` `c`   | Catapult | 6     |
| `D` `d`   | Dragon   | 7     |
| `G` `g`   | General  | none  |
| `#`       | Wall     | none  |
| `.`       | Empty    | none  |

For example, white starts with this board in `tests/cases/4/white/tests/0.txt`:

```
.Z.Z....g
..Z......
.........
.........
.........
.........
.m.......
..m......
G........
```

The engine moves the Zombie on the third column of the second row forward, so it writes this board:

```
.ZZZ....g
.........
.........
.........
.........
.........
.m.......
..m......
G........
```

## Run the tests

Each test case is a board in `tests/cases/<grade>/<color>/tests/` with the expected result in the matching `answers/` folder. The script builds the project into `bin/test/`, runs every case, and compares the output with `diff -b`:

```sh
./tests/test.sh
```

To run part of the suite, pass a grade, a grade and a color, or a grade, a color, and a test number:

```sh
./tests/test.sh 5
./tests/test.sh 5 black
./tests/test.sh 5 black 12
```

The script writes each result to an `output/` folder next to the `tests/` folder. Git ignores these folders.

## Project layout

- `src/Program.cs` parses the command-line arguments.
- `src/Game.cs` loads the board, runs the search, and saves the result.
- `src/FileIO.cs` reads, validates, and writes board files.
- `src/Board.cs` holds the squares and generates legal moves.
- `src/Piece.cs` is the base class for pieces. Each piece type has its own class in `src/Pieces/`.
- `src/Evaluation.cs` scores a board by material.
- `src/Search.cs` picks the move.
- `src/Exceptions.cs` defines the exceptions for invalid input.

## How the engine picks a move

The engine scores a board by material only. A player's material advantage is the value of their pieces minus the value of the opponent's pieces, using the values in the table above. Walls and Generals don't count. A Jester that converts an enemy piece gains twice that piece's value, because the opponent loses the piece and the player gains it.

To pick a move, the engine works through three steps. It stops at the first step that leaves a single move:

1. Play a move that leaves the opponent with no legal reply. That move wins the game.
2. Keep the moves with the greatest material advantage.
3. Break ties by looking two moves further ahead: the opponent's reply and the engine's response. Pick the tied move with the best score at the end.

Step 3 uses alpha-beta pruning in negamax form. Negamax scores each board from the side of the player to move, so one recursive method searches for both players. The engine assumes the opponent picks the reply with the greatest material advantage for them. When several replies tie, the engine scores the move by the worst of them. As a result, the engine prefers gains the opponent can't avoid, such as a fork of two pieces.

A move is legal only if it doesn't leave the mover's General in danger. To check, the engine plays the move on a copy of the board and generates the opponent's moves. The engine keeps moves in the order it generates them and never sorts tied moves, so the same board always gives the same move.
