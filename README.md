# OOP Homework - Interface and Abstract Class

This repository contains two Windows Forms applications written in C# for the Object Oriented Programming course. Each project solves one question of the assignment and connects the classes to a user interface.

| Question | Project | Concept |
|----------|---------|---------|
| 1 | [TransportApp](./TransportApp) | Interface |
| 2 | [AnimalSoundApp](./AnimalSoundApp) | Abstract Class |

---

## Question 1 - TransportApp (Interface)

A municipality wants to manage different public transport vehicles (Bus, Metro) in one system. All vehicles share common properties (capacity, route number) and must have the same behaviors (taking passengers, collecting fares), but each vehicle does them in its own way.

**Solution**

- `ITransportVehicle` interface defines the contract:
  - `int Capacity { get; set; }`
  - `int RouteNo { get; set; }`
  - `string TakePassenger()`
  - `decimal CollectFare()`
  - `string ShowInfo()`
- `Bus` implements the interface. Passengers get on by scanning their cards.
- `Metro` implements the interface. Passengers pass through turnstiles.
- No object is created from the interface itself. The form creates a `Bus` or a `Metro` and manages it through an `ITransportVehicle` reference (polymorphism).

**User Interface**

The user selects a vehicle type, enters the route number and capacity, then uses the **Take Passenger**, **Collect Fare** and **Show Info** buttons. Results are listed in a ListBox. Empty or invalid inputs are checked with a MessageBox.

![TransportApp](./TransportApp/screenshots/04_form_running.png)

---

## Question 2 - AnimalSoundApp (Abstract Class)

An application has to record and play the sounds of different animals (Dog, Duck). Every animal added to the system must have a `MakeSound()` method, and the application must be able to call it no matter which animal it is.

**Solution**

- `Animal` is an abstract class:
  - `string Name` and `string Species` properties
  - `abstract string MakeSound()` that every subclass has to override
  - `string GetInfo()` concrete method shared by all animals
- `Dog` and `Duck` inherit from `Animal` and override `MakeSound()`.
- An `Animal` object cannot be created directly. Recorded animals are kept in a `List<Animal>`, so the application calls `MakeSound()` without knowing the exact type.

**User Interface**

The user selects an animal and enters a name. **Make Sound** shows the sound and records it to the list. Selecting a record and clicking **Play Selected** plays that sound again.

![AnimalSoundApp - Make Sound](./AnimalSoundApp/screenshots/05_form_make_sound.png)
![AnimalSoundApp - Play Recording](./AnimalSoundApp/screenshots/06_form_play_recording.png)

---

## Project Structure

Each solution has two projects. The class library holds the interface / abstract class and the concrete classes. The Windows Forms project references the class library and uses these classes from the form.

```
oop-homework/
├── TransportApp/
│   ├── TransportApp/              # Windows Forms UI
│   ├── TransportAppClasses/       # ITransportVehicle, Bus, Metro
│   ├── screenshots/
│   └── TransportApp.sln
└── AnimalSoundApp/
    ├── AnimalSoundApp/            # Windows Forms UI
    ├── AnimalSoundAppClasses/     # Animal, Dog, Duck
    ├── screenshots/
    └── AnimalSoundApp.sln
```

## Interface vs Abstract Class

| | Interface | Abstract Class |
|---|-----------|----------------|
| Contains | Only member signatures | Fields, properties, concrete and abstract methods |
| Relationship | "can do" | "is a" |
| Inheritance | A class can implement more than one | A class can inherit only one |
| Used in | TransportApp | AnimalSoundApp |

## How to Run

**Requirements:** Windows, Visual Studio 2022, .NET 9 SDK

1. Clone the repository.
2. Open `TransportApp/TransportApp.sln` or `AnimalSoundApp/AnimalSoundApp.sln` in Visual Studio.
3. Press **F5** to run.
