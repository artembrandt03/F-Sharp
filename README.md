# F# From the Ground Up

My work from the Udemy course **[F# From the Ground Up](https://www.udemy.com/course/fsharp-from-the-ground-up/)** by Kit Eason. It includes the lesson code, extra practice exercises, a cheat sheet and mock interview projects.

## Why I took this course

I needed to learn F# quickly, and this course looked like the most efficient way to do it. It covers the core of the language in short, practical lessons, built around small console programs.

## Where I am now

I understand the basic concepts and everything the course covers: records, option types, discriminated unions, pattern matching, collection functions, sequences, generics, classes and more.

I still need a lot of practice to master the language. Most of my experience is with object-oriented languages like **Java** and **C#**, and F# is functional first. It favours immutable data, expressions instead of statements, and pipelines of small functions instead of classes and loops. Thinking that way is the part that takes the most practice.

## What's in this repository

| Folder | Contents |
|---|---|
| `01_…` to `22_…` | One folder per course section, in order |
| [`Practice Exercises`](Practice%20Exercises) | Extra exercises for lessons 2–11: bugs to fix (Easy) and code to write (Medium) |
| [`Cheat Sheet`](Cheat%20Sheet) | A guide to the whole course, and three mock interview projects |

### Course sections

| Folder | Topic |
|---|---|
| `01_Introduction` | Course introduction (no code) |
| `02_YourFirstFSharpProgram` | Console programs, `main`, command-line arguments |
| `03_ConditionalBranchingWithIfElse` | `if / elif / else` as expressions |
| `04_LoopsAndIteration` | `for` loops and mutable values |
| `05_ForwardPiping` | The `\|>` operator and lambdas |
| `06_CollectionFunctionsPart1` | `map`, `filter`, `iter`, `sum`, `sortBy` and friends |
| `07_RecordTypes` | Records |
| `08_MissingData` | Option types |
| `09_ArgumentsAndParameters` | Currying and partial application |
| `10_OrganizingProjectsIntoFiles` | Namespaces, modules and file order |
| `11_DiscriminatedUnions` | Discriminated unions |
| `12_PatternMatching` | Pattern matching, plus [my walkthrough](12_PatternMatching/PatternMatching-Explained.md) |
| `13_HandlingExceptions` | `try...with`, `raise`, `failwith` |
| `14_Generics` | Generic types and `inline` functions |
| `15_CollectionFunctionsPart2` | `groupBy`, tuples, sorting groups |
| `16_CreatingAndPopulatingArrays` | Array literals, comprehensions, `Array.init` |
| `17_Sequences` | Lazy sequences, and when to use them instead of arrays |
| `18_CreatingSequences` | `Seq.init`, infinite sequences, `Seq.unfold` |
| `19_Dictionaries` | .NET dictionaries, `dict`, `readOnlyDict` |
| `20_FSharpMaps` | Immutable F# maps |
| `21_ObjectOrientationAndClasses` | Classes, constructors, properties, methods |
| `22_FSharpLists` | Immutable linked lists and `head :: tail` |

Most sections contain:

- `Before`: the starting code for the lesson, which I completed while following along
- `After`: the lecturer's finished version
- `Ex1Before` / `Ex1After` (and so on): an exercise and its solution
