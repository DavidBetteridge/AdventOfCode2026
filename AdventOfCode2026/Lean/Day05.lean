-- lake build && lake env lean --run Day04.lean
import AoC
import Std
open AoC

def Day := "Day05"

def appendButton (value: Nat) (screen: Nat) : Nat :=
  if screen == 0 then value else (screen * 10) + value

example : appendButton 3 0 = 3 := by rfl
example : appendButton 3 3 = 33 := by rfl


def multiplyButton (value: Nat) (screen: Nat) : Nat :=
  if screen == 0 then  0 else screen * value

example : multiplyButton 3 0 = 0 := by rfl
example : multiplyButton 3 4 = 12 := by rfl


def divideButton (value: Nat) (screen: Nat) : Nat :=
  if screen == 0 then 0 else screen / value

example : divideButton 3 0 = 0 := by rfl
example : divideButton 3 12 = 4 := by rfl
example : divideButton 3 12 = 4 := by rfl


def replaceButton (oldValue: String) (newValue: String)  (screen: Nat) : Nat :=
  ((toString screen).replace oldValue newValue).toNat!

-- example : replaceButton "1" "2" 1113 = 2223 := by decide
-- example : replaceButton "1" "2" 3331 = 3332 := by decide

def octButton (screen: Nat) : Nat :=
  (Nat.toDigits 8 screen) |> String.ofList |> String.toNat!

-- example : octButton 7 = 7 := by rfl


def backspaceButton (screen: Nat) : Nat :=
  screen / 10

example : backspaceButton 123 = 12 := by rfl

def parseButton (buttonText : String) : Nat → Nat :=
  let buttonText := buttonText.drop 1 |>.dropEnd 1 |> toString
  if buttonText == "oct" then
    octButton
  else if buttonText == "bksp" then
    backspaceButton
  else if let [oldValue, newValue] := buttonText.splitOn "->" then
    replaceButton oldValue newValue
  else if buttonText.startsWith "/" then
    divideButton (buttonText.dropPrefix "/").toNat!
  else if buttonText.startsWith "*" then
    multiplyButton ((buttonText.dropPrefix "*").toNat!)
  else
    appendButton buttonText.toNat!

def doubles (xs : List α) : List (α × α) :=
    xs.flatMap fun a =>
      xs.map fun b =>
        (a, b)

def triples (xs : List α) : List (α × α × α) :=
  xs.flatMap fun a =>
    xs.flatMap fun b =>
      xs.map fun c =>
        (a, b, c)

def unionAll (xss : List (List α)) [BEq α] : List α :=
  xss.flatten.eraseDups

def solver (buttons : List (Nat->Nat)) : Nat := Id.run do
  let mut q := #[0]
  let mut head := 0
  let mut outcomes : Std.HashSet Nat := {}

  outcomes := outcomes.insert 0

  while head < q.size do
    let screen := q[head]!
    head := head + 1

    for button in buttons do
      let screen1 := button screen
      if screen1 < 10000 then
         if !outcomes.contains screen1 then
          outcomes := outcomes.insert screen1
          q := q.push screen1

  return outcomes.toList |> List.sum


def solvePart1 (filename:String) : IO Nat := do
  let text := ← AoC.readTextFile Day filename
  let buttons := text.splitOn " " |> List.map parseButton
  let noButton := [0]
  let oneButton := buttons |> List.map fun button1 => button1 0
  let twoButtons := doubles buttons |> List.map fun (button1, button2) => button1 0 |> button2
  let threeButtons := triples buttons |> List.map fun (button1, button2, button3) => button1 0 |> button2 |> button3
  unionAll [noButton, oneButton, twoButtons, threeButtons] |> List.sum |> pure



def solvePart2 (filename:String) : IO Nat := do
  let text := ← AoC.readTextFile Day filename
  let buttons := text.splitOn " " |> List.map parseButton
  let result := solver buttons
  pure result


def main : IO Unit := do
  AoC.solve solvePart1 Day "Part1" "Sample.txt" 4268
  AoC.solve solvePart1 Day "Part1" "Puzzle.txt" 21013
  AoC.solve solvePart2 Day "Part2" "Sample.txt" 35332647
  AoC.solve solvePart2 Day "Part2" "Puzzle.txt" 39895704
