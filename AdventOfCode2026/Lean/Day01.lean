-- lake build && lake env lean --run Day01.lean
import AoC

open AoC

def removeDuplicates : List (Nat × Nat) → List (Nat × Nat)
  | [] => []
  | x::y::xs => if x == y then (removeDuplicates (y::xs)) else x :: (removeDuplicates (y::xs))
  | x::[] => [x]

def take : Nat → List α → List α
  | 0, _ => []
  | _, [] => []
  | n + 1, x :: xs => x :: take n xs


def solvePart1 (filename:String) : IO Nat := do
  let contents ← AoC.readLines "Day01" filename
  let typed := contents.toList.map fun line => line.toNat!
  let counts := typed.map fun value => (value, (typed.count value))
  let ordered := counts.mergeSort fun value other => value.snd > other.snd
  let distinct := removeDuplicates ordered
  let first := take 3 distinct
  let firstValues := first.map fun pair => pair.fst
  let result := firstValues.prod
  pure result


def solvePart2 (filename:String) : IO Nat := do
  let contents ← AoC.readLines "Day01" filename
  let typed := contents.toList.map fun line => line.toNat!
  let counts := typed.map fun value => (value, (typed.count value))
  let ordered := counts.mergeSort fun value other => value.snd < other.snd
  let distinct := removeDuplicates ordered
  let first := take 3 distinct
  let firstValues := first.map fun pair => pair.fst
  let result := firstValues.prod
  pure result


def main : IO Unit := do
  AoC.solve solvePart1 "Day01-Part1" "Sample.txt" 186276
  AoC.solve solvePart1 "Day01-Part1" "Puzzle.txt" 26547168
  AoC.solve solvePart2 "Day01-Part2" "Sample.txt" 193050
  AoC.solve solvePart2 "Day01-Part2" "Puzzle.txt" 44242704
