-- lake build && lake env lean --run Day02.lean
import AoC
open AoC

def Day := "Day02"

def distance (pair: UInt8 × UInt8) : Nat :=
  let waypoints := "roygbv"
  let start := waypoints.toList.idxOf (Char.ofNat pair.fst.toNat)
  let finish := waypoints.toList.idxOf (Char.ofNat pair.snd.toNat)
  if finish <= start then (finish + 6 - start ) else finish - start

def solvePart1 (filename:String) : IO Nat := do
  let program := (← AoC.readTextFile Day filename).toByteArray.toList
  program |> List.zip (UInt8.ofNat 114 :: program)
          |> List.map distance
          |> List.sum
          |> pure


-- def solvePart2 (filename:String) : IO Nat := do
--   let file := ← AoC.readTextFile Day filename
--   pure 0


def main : IO Unit := do
  AoC.solve solvePart1 "Day02-Part1" "Sample.txt" 16
  AoC.solve solvePart1 "Day02-Part1" "Puzzle.txt" 3585
  -- AoC.solve solvePart2 "Day02-Part2" "Sample.txt" 193050
  -- AoC.solve solvePart2 "Day02-Part2" "Puzzle.txt" 44242704
