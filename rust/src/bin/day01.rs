use std::cmp::Reverse;
use itertools::Itertools;

fn main() {
    let input = include_str!("../../../inputs/day01.txt");

    println!("Part 1: {}", part1(input));
    println!("Part 2: {}", part2(input));
}

fn part1(input: &str) -> i64 {
    input
        .lines()
        .map(|l| l.parse::<i64>().unwrap())
        .counts()
        .iter()
        .sorted_by_key(|(_, v)| Reverse(**v))
        .take(3)
        .map(|(k, _)| *k)
        .product()
}

fn part2(input: &str) -> i64 {
    input
        .lines()
        .map(|l| l.parse::<i64>().unwrap())
        .counts()
        .iter()
        .sorted_by_key(|(_, v)| **v)
        .take(3)
        .map(|(k, _)| *k)
        .product()
}
