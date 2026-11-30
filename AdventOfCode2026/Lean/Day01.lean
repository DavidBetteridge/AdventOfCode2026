-- lake build && lake env lean --run Day01.lean
import AoC

open AoC


def solvePart1 (filename:String) (expected:Nat) : IO Unit := do
  let contents ← AoC.readLines "Day01" filename
  let actual := contents.size
  if actual != expected then
    throw <| IO.Error.userError s!"For {filename} Expected {expected}, got {actual}"  
 
def solvePart2 (filename:String) : IO Unit := do
  let contents ← AoC.readTextFile "Day01" filename
  IO.println contents 


def main : IO Unit := do
  solvePart1 "Part1_Sample.txt" 2
  solvePart1 "Part1.txt" 40

  
  
  
  
