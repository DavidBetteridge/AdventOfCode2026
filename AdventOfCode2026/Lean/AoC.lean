namespace AoC

def readTextFile (dayNumber: String) (filename : String) : IO String := do
  let path := s!"/Users/davidbetteridge/Personal/AdventOfCode2026/AdventOfCode2026/{dayNumber}/{filename}"
  IO.FS.readFile path


def readLines (dayNumber: String) (filename : String) : IO (Array String) := do
  let path := s!"/Users/davidbetteridge/Personal/AdventOfCode2026/AdventOfCode2026/{dayNumber}/{filename}"
  IO.FS.lines path


def solve (solver: (filename : String) -> IO Nat) (day:String) (part:String) (filename:String) (expected:Nat) : IO Unit := do
  let actual ← solver filename
  if actual != expected then
    throw <| IO.Error.userError s!"For {day} {part} {filename} Expected {expected}, got {actual}"
