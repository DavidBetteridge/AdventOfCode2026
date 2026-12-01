-- lake build && lake env lean --run Day01.lean
import AoC

open AoC

def take : Nat → List α → List α
  | 0, _ => []
  | _, [] => []
  | n + 1, x :: xs => x :: take n xs

def addCounts (list: List (Nat × Nat)) : List (Nat × Nat) :=
  match list with
  | [] => []
  | (elm,cnt)::y::xs => if elm == y.fst then (addCounts ((elm,(cnt+1))::xs)) else (elm,cnt) :: (addCounts (y::xs))
  | x::[] => [x]
  termination_by list.length

def solvePart1 (filename:String) : IO Nat := do
  (← AoC.readLines "Day01" filename)
        |> Array.toList
        |> List.map (·.toNat!)
        |> fun list => list.mergeSort (· > ·)
        |> List.map (·, 1)
        |> addCounts
        |> fun list => list.mergeSort (·.snd > ·.snd)
        |> take 3
        |> List.map (·.fst)
        |> List.prod
        |> pure


def solvePart2 (filename:String) : IO Nat := do
  (← AoC.readLines "Day01" filename)
        |> Array.toList
        |> List.map (·.toNat!)
        |> fun list => list.mergeSort (· > ·)
        |> List.map (·, 1)
        |> addCounts
        |> fun list => list.mergeSort (·.snd < ·.snd)
        |> take 3
        |> List.map (·.fst)
        |> List.prod
        |> pure


def main : IO Unit := do
  AoC.solve solvePart1 "Day01-Part1" "Sample.txt" 186276
  AoC.solve solvePart1 "Day01-Part1" "Puzzle.txt" 26547168
  AoC.solve solvePart2 "Day01-Part2" "Sample.txt" 193050
  AoC.solve solvePart2 "Day01-Part2" "Puzzle.txt" 44242704
