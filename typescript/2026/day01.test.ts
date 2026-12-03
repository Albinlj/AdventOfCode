import { test } from 'node:test'
import assert from 'node:assert/strict'
import { readFileSync } from 'node:fs'
import { sum } from 'ramda'

const input = readFileSync(new URL('day01.input.txt', import.meta.url), 'utf8')

const example = `
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
`

test('day01', () => {
  assert.equal(part1(example), 186276)
  assert.equal(part1(input), 41573070)

  assert.equal(part2(example), 193050)
  assert.equal(part2(input), 171338496)
})

function part1(input: string) {
  const lines = input
    .trim()
    .split('\n')
    .map((a) => parseInt(a))
  const map = new Map()

  for (const line of lines) {
    const current = map.getOrInsert(line, 0)
    map.set(line, current + 1)
  }

  const grej = Array.from(map).toSorted(([a, b], [c, d]) => d - b)
  

  return grej
    .slice(0, 3)
    .map(([a, b]) => a)
    .reduce((a, b) => a * b)
}

function part2(input: string) {
  const lines = input
    .trim()
    .split('\n')
    .map((a) => parseInt(a))
  const map = new Map()

  for (const line of lines) {
    const current = map.getOrInsert(line, 0)
    map.set(line, current + 1)
  }

  const grej = Array.from(map).toSorted(([a, b], [c, d]) =>  b-d)
  

  return grej
    .slice(0, 3)
    .map(([a, b]) => a)
    .reduce((a, b) => a * b)
}
