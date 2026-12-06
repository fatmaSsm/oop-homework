# OOP Homework - Interface and Abstract Class

Two C# Windows Forms applications prepared for the Object Oriented Programming course. Each project answers one question of the assignment and connects the classes to a user interface.

| Question | Project | Concept |
|----------|---------|---------|
| 1 | [TransportApp](./TransportApp) | Interface |
| 2 | [AnimalSoundApp](./AnimalSoundApp) | Abstract Class |

## Question 1 - TransportApp (Interface)

A municipality manages different transport vehicles (Bus, Metro). All vehicles have a capacity and a route number, and all of them must take passengers and collect fares, but each vehicle does this in its own way.

- `ITransportVehicle` defines `Capacity`, `RouteNo`, `TakePassenger()`, `CollectFare()` and `ShowInfo()`.
- `Bus` implements the interface and uses a card reader.
- `Metro` implements the interface and uses turnstiles.
- The form creates a `Bus` or a `Metro` and uses it through an `ITransportVehicle` reference.

### Screenshots

**Interface**

![Interface](./TransportApp/screenshots/01_transport_vehicle_interface.png)

**Bus and Metro classes**

![Bus and Metro](./TransportApp/screenshots/02_bus_metro_classes.png)

**Form code**

![Form code](./TransportApp/screenshots/03_form_code.png)

## Question 2 - AnimalSoundApp (Abstract Class)

An application records and plays the sounds of different animals (Dog, Duck). Every animal must have a `MakeSound()` method, and the application must be able to call it for any animal.

- `Animal` is an abstract class with `Name`, `Species`, an abstract `MakeSound()` method and a concrete `GetInfo()` method.
- `Dog` and `Duck` inherit from `Animal` and override `MakeSound()`.
- Recorded animals are kept in a `List<Animal>`, so the form calls `MakeSound()` without knowing the exact type.

### Screenshots

**Abstract class**

![Animal](./AnimalSoundApp/screenshots/01_animal_abstract_class.png)

**Dog class**

![Dog](./AnimalSoundApp/screenshots/02_dog_class.png)

**Duck class**

![Duck](./AnimalSoundApp/screenshots/03_duck_class.png)

**Form code**

![Form code](./AnimalSoundApp/screenshots/04_form_code.png)

## Project Structure

```
oop-homework/
├── TransportApp/
│   ├── TransportApp/              Windows Forms UI
│   ├── TransportAppClasses/       ITransportVehicle, Bus, Metro
│   └── screenshots/
└── AnimalSoundApp/
    ├── AnimalSoundApp/            Windows Forms UI
    ├── AnimalSoundAppClasses/     Animal, Dog, Duck
    └── screenshots/
```

## How to Run

Requirements: Windows, Visual Studio 2022, .NET 9

1. Clone the repository.
2. Open `TransportApp.sln` or `AnimalSoundApp.sln` in Visual Studio.
3. Press **F5**.
