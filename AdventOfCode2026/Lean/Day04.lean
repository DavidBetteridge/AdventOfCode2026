-- lake build && lake env lean --run Day04.lean
import AoC
open AoC

def Day := "Day04"

def hasSingleColour (colours : List Char) : Bool :=
  match colours with
  | [] => true
  | _::[] => true
  | x::y::rest => if x == y then (hasSingleColour (y::rest)) else false

def isOffsetValid (offset: Nat) (length: Nat) (barCode: List Char) : Bool :=
  List.range (barCode.length)
      |> List.filter (fun ind => ind % length == offset)
      |> List.map (fun ind => barCode[ind]!)
      |> List.filter (· != '?')
      |> hasSingleColour

def isSubStringLengthPossible (length: Nat) (barCode:String) : Bool :=
  let barCodeList := barCode.toList
  let offsets := List.range length
  List.all offsets (fun offset => isOffsetValid offset length barCodeList)

def shortestSubStringLength (barCode:String) : Nat :=
  let solution := List.range (barCode.length - 1)
               |> List.find? fun length => isSubStringLengthPossible (length + 1) barCode
  match solution with
  | some x => x + 1
  | none => barCode.length


theorem example0a : isOffsetValid 1 3 "rgbrgbrgbr".toList = true := by decide
theorem example0c : isSubStringLengthPossible 3 "rgbrgbrgbr" = true := by decide
theorem example1 : shortestSubStringLength "rgbrgbrgbr" = 3 := by decide
theorem example2 : shortestSubStringLength "?rv" = 2 := by decide


def solvePart1 (filename:String) : IO Nat := do
  let barcodes := (← AoC.readLines Day filename).toList
  barcodes |> List.map shortestSubStringLength
           |> List.sum
           |> pure

def join (barcodes: List String) : String :=
  match barcodes with
  | [] => ""
  | x::[] => x
  | x::xs => x.append (join xs)

def solvePart2 (filename:String) : IO Nat := do
  let barcodes := (← AoC.readLines Day filename).toList
  barcodes |> join |> shortestSubStringLength |> pure

def main : IO Unit := do
  AoC.solve solvePart1 "Day04-Part1" "Sample.txt" 16
  AoC.solve solvePart1 "Day04-Part1" "Puzzle.txt" 8046
  AoC.solve solvePart2 "Day04-Part2" "Sample2.txt" 16
  AoC.solve solvePart2 "Day04-Part2" "Puzzle.txt" 1855
