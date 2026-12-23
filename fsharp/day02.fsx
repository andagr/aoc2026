let waypoints = ['r', 1; 'o', 2; 'y', 3; 'g', 4; 'b', 5; 'v', 6] |> Map.ofList

let dist (s, e) =
  let s = waypoints |> Map.find s
  let e = waypoints |> Map.find e
  if e > s then e - s
  else e - s + 6

let solve1 program =
  program
  |> Array.pairwise
  |> Array.map dist
  |> Array.sum

let input =
  System.IO.File.ReadAllText "inputs/day02.txt"
  |> fun i -> i.Trim()
  |> fun i -> $"r{i}"
  |> fun p -> p.ToCharArray()

let answer1 = solve1 input

let solve2 (program: char array) =
  program[1..]
  |> Array.sortBy (fun w -> 
    if w = 'r' then -100
    else -(waypoints |> Map.find w))
  |> Array.insertAt 0 'r'
  |> solve1


let answer2 = solve2 input
