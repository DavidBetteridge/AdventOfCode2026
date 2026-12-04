-- lake build && lake env lean --run Day04.lean
import AoC
open AoC

def Day := "Day04"

def hasSingleColour (colours : List Char) : Bool :=
  match colours with
  | [] => true
  | _::[] => true
  | x::y::rest => if x == y then (hasSingleColour (y::rest)) else false

example : hasSingleColour "?rv".toList = false := by rfl
example : hasSingleColour "aa".toList = true := by rfl


def isOffsetValid (offset: Nat) (length: Nat) (barCode: List Char) : Bool :=
  List.range (barCode.length)
      |> List.filter (fun ind => ind % length == offset)
      |> List.map (fun ind => barCode[ind]!)
      |> List.filter (· != '?')
      |> hasSingleColour

example : isOffsetValid 1 3 "rgbrgbrgbr".toList = true := by decide


def isSubStringLengthPossible (length: Nat) (barCode:String) : Bool :=
  List.all (List.range length) (fun offset => isOffsetValid offset length barCode.toList)

example : isSubStringLengthPossible 3 "rgbrgbrgbr" = true := by decide


def shortestSubStringLength (barCode:String) : Nat :=
  let solution := List.range (barCode.length - 1)
               |> List.map (· + 1)
               |> List.find? fun length => isSubStringLengthPossible length barCode
  solution.getD barCode.length

example : shortestSubStringLength "rgbrgbrgbr" = 3 := by decide
example : shortestSubStringLength "?rv" = 2 := by decide


def solvePart1 (filename:String) : IO Nat := do
  (← AoC.readLines Day filename).toList
   |> List.map shortestSubStringLength
   |> List.sum
   |> pure

def solvePart2 (filename:String) : IO Nat := do
  (← AoC.readLines Day filename).toList
    |> List.foldl (· ++ ·) ""
    |> shortestSubStringLength
    |> pure

def main : IO Unit := do
  AoC.solve solvePart1 "Day04-Part1" "Sample.txt" 16
  AoC.solve solvePart1 "Day04-Part1" "Puzzle.txt" 8046
  AoC.solve solvePart2 "Day04-Part2" "Sample2.txt" 16
  AoC.solve solvePart2 "Day04-Part2" "Puzzle.txt" 1855
