# CSE 210 Final Project Structure

This folder is a physical blueprint for building the four programs. Each program has its own folder, and every class belongs in its own `.cs` file.

## Folder layout

```text
FinalProjectStructure/
├── README.md
├── Program1_Abstraction/
│   ├── Program.cs
│   ├── Video.cs
│   └── Comment.cs
├── Program2_Encapsulation/
│   ├── Program.cs
│   ├── Product.cs
│   ├── Customer.cs
│   ├── Address.cs
│   └── Order.cs
├── Program3_Inheritance/
│   ├── Program.cs
│   ├── Address.cs
│   ├── Event.cs
│   ├── Lecture.cs
│   ├── Reception.cs
│   └── OutdoorGathering.cs
└── Program4_Polymorphism/
    ├── Program.cs
    ├── Activity.cs
    ├── Running.cs
    ├── Cycling.cs
    └── Swimming.cs
```

## Build order

1. Add the data and methods to each class file.
2. Put shared information in the base classes (`Event` and `Activity`).
3. Put specialized information in the derived classes.
4. Use each `Program.cs` file to create objects and display the required results.

The class files are intentionally empty so the project can be built out step by step.
