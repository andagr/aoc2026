let forest = System.IO.File.ReadAllText "inputs/day03.txt" |> fun i -> i.Trim()

let grid =
  forest.Split("\n")
  |> Array.map (fun row -> row.ToCharArray())

let getSquareCountsFrom x y =
  [|
    for x2 = x + 1 to Array.length grid[y] - 1 do
      let y2 = y + (x2 - x)
      if y2 <= Array.length grid - 1 && grid[y][x2] = '#' && grid[y2][x] = '#' && grid[y2][x2] = '#' then 1
      else 0
  |]

let findSquares () =
  [|
    for y = 0 to Array.length grid - 2 do
      for x = 0 to Array.length grid[y] - 2 do
        if grid[y][x] = '#' then getSquareCountsFrom x y |> Array.sum
        else 0
  |]
  |> Array.sum

let answer1 = findSquares ()