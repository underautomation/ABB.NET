# ABB Robot Communication SDK for .NET

[![NuGet](https://img.shields.io/nuget/v/UnderAutomation.ABB?label=NuGet&logo=nuget)](https://www.nuget.org/packages/UnderAutomation.ABB/)
[![NuGet downloads](https://img.shields.io/nuget/dt/UnderAutomation.ABB?label=Downloads&logo=nuget)](https://www.nuget.org/packages/UnderAutomation.ABB/)
[![.NET Framework](https://img.shields.io/badge/.NET_Framework-3.5+-blueviolet)](#compatibility)
[![.NET Standard](https://img.shields.io/badge/.NET_Standard-2.0_2.1-blueviolet)](#compatibility)
[![.NET](https://img.shields.io/badge/.NET-5_to_10-blueviolet)](#compatibility)
[![License](https://img.shields.io/badge/license-commercial-blue)](https://underautomation.com/abb/eula)

**UnderAutomation.ABB** is a fully managed .NET SDK that talks to ABB industrial robot controllers over
**Robot Web Services (RWS)**. It works the same way on **IRC5** (RobotWare 6) and on **OmniCore**
(RobotWare 7). Nothing is installed on the controller. No RobotStudio, no PC SDK, no ABB runtime.

Use it to read and write RAPID variables, control I/O, read positions, jog the robot, manage programs,
files and backups, and follow the state of the controller, from a normal .NET application.

The SDK also contains a client for **Externally Guided Motion (EGM)**: the application reads the position
of the robot up to 250 times per second and guides the robot in real time.

- Product page: [underautomation.com/abb](https://underautomation.com/abb)
- Documentation: [underautomation.com/abb/documentation](https://underautomation.com/abb/documentation)
- Also available for Python: [ABB.py](https://github.com/underautomation/ABB.py)

## What you can do

- **RAPID variables and programs:** read and write variables, persistents and constants, including
  `robtarget` and record types. Start and stop tasks, move the program pointer, load and save modules,
  search the symbols of the loaded program.
- **Inputs / Outputs:** list, read and write digital, analog and group signals. Pulse, invert or simulate
  a signal. Browse and configure I/O devices and networks.
- **Position and kinematics:** read the current `robtarget` and `jointtarget`, convert between Cartesian
  pose and joint values, jog the robot, set a position target.
- **Real-time motion (EGM):** read the position of the robot at each cycle of the controller, every 4 ms by
  default. Send joint or pose targets that the robot follows, correct a programmed path with the values of
  a sensor, exchange values with the RAPID program.
- **Planned trajectories (EGM):** compute joint moves, lines, circles, splines and shapes with limits of
  speed, acceleration and jerk. Play them in a queue with an override, a pause and a smooth stop, or follow
  a target that changes at any time.
- **Controller and state:** read the identity and the options, follow the operation mode, the controller
  state and the speed ratio, set the clock, the language and the network.
- **Backup and restore:** create a full backup, check it, and restore it.
- **File system:** browse the controller file system, download and upload files, create, copy, rename
  and delete files and directories.
- **Event log:** read the event log by domain, in the language you ask, and clear it.
- **System and energy:** read the system product list, the options and the energy counters.
- **Mastership:** request and release the edit and motion mastership, explicitly or implicitly.
- **Discovery:** find the ABB controllers of the local network, and the virtual controllers running on
  this machine, without a license and without a known address.
- **One API for both controller generations:** the same code runs on IRC5 (RWS 1.0) and on OmniCore
  (RWS 2.0). Only one connection parameter changes.
- **Sync and async:** every service method has a synchronous version and, from .NET Framework 4.5 on,
  an `...Async` version that takes a `CancellationToken`.

Robot Web Services is part of a standard system: no ABB option is required on the controller for it. Only EGM
needs more: the RobotWare option Externally Guided Motion (689-1 on RobotWare 6, 3124-1 on RobotWare 7) and a
RAPID program that runs the EGM instructions.

## Example application

A Windows Forms application shows every feature of the SDK. Its source code is in this repository, in
[`UnderAutomation.ABB.Showcase.Forms`](UnderAutomation.ABB.Showcase.Forms).

**Download:** [UnderAutomation.ABB.Showcase.Forms.exe](https://github.com/underautomation/ABB.NET/releases/latest/download/UnderAutomation.ABB.Showcase.Forms.exe) ([all releases](https://github.com/underautomation/ABB.NET/releases))

**Controller, backup and state**

![Controller demo](https://underautomation.com/abb/WinformsScreenshots/Rws.jpg)

**RAPID variables and programs**

![RAPID demo](https://underautomation.com/abb/WinformsScreenshots/RwsRapid.jpg)

**Inputs / Outputs**

![I/O demo](https://underautomation.com/abb/WinformsScreenshots/RwsIo.jpg)

**Position and kinematics**

![Motion system demo](https://underautomation.com/abb/WinformsScreenshots/RwsMotionSystem.jpg)

**Externally Guided Motion (EGM)**

![EGM demo](https://underautomation.com/abb/WinformsScreenshots/Egm.jpg)

## Installation

```bash
dotnet add package UnderAutomation.ABB
```

Or with the NuGet Package Manager console:

```
Install-Package UnderAutomation.ABB
```

You can also download `UnderAutomation.ABB.zip` from the [releases page](https://github.com/underautomation/ABB.NET/releases).
It contains one folder per target framework. On Windows, unblock the zip file before you extract it
(right-click, "Properties", "Unblock"), then reference the DLL of your framework.

## Getting started

### 1. Connect

```csharp
using UnderAutomation.ABB;

// The SDK runs in trial mode for 30 days. Register your key to remove the trial limit.
AbbController.RegisterLicense("Your Company", "your-license-key");

var robot = new AbbController();
robot.Connect("192.168.125.1");

var identity = robot.Rws.Controller.GetIdentity();
Console.WriteLine(identity.Name);

robot.Disconnect();
```

### 2. Choose the controller generation

The default is OmniCore (RWS 2.0). For an IRC5 controller, set the version to `RwsVersion.Irc5_V1_0`.
The rest of your code does not change.

```csharp
var parameters = new ConnectionParameters("192.168.125.1");
parameters.Rws.Username = "Default User";
parameters.Rws.Password = "robotics";
parameters.Rws.UseHttps = true;                     // OmniCore is reached over HTTPS
parameters.Rws.Version  = RwsVersion.OmniCore_V2_0; // or RwsVersion.Irc5_V1_0 for IRC5

var robot = new AbbController();
robot.Connect(parameters);
```

## Features

The services of the controller are reached through `robot.Rws`:
`Controller`, `Io`, `Rapid`, `MotionSystem`, `Panel`, `System`, `File`, `Elog`, `Mastership`.
The real-time motion is reached through `robot.Egm`.

### RAPID variables and programs

```csharp
// Read a RAPID symbol, the value comes back the way RAPID writes it
var reg1 = robot.Rws.Rapid.GetSymbolValue("RAPID/T_ROB1/user/reg1");
Console.WriteLine(reg1.Value);

// Write a symbol (needs the edit mastership in automatic mode)
robot.Rws.Mastership.Request(MastershipDomain.Edit);
robot.Rws.Rapid.SetSymbolValue("RAPID/T_ROB1/user/reg1", "42");
robot.Rws.Mastership.Release();

// Start and stop the program
robot.Rws.Rapid.Start();
robot.Rws.Rapid.Stop();

// Load a module, list tasks, follow the execution state
robot.Rws.Rapid.LoadModule("T_ROB1", "HOME:/mymodule.mod", replace: true);
var tasks = robot.Rws.Rapid.GetTasks();
var state = robot.Rws.Rapid.GetExecutionState();
```

### Inputs / Outputs

```csharp
// List every signal
IoSignalItem[] signals = robot.Rws.Io.GetSignals();

// Read one signal
IoSignalItem di1 = robot.Rws.Io.GetSignal("EtherNetIP", "d652", "DI_01");
Console.WriteLine(di1.LogicalValue);

// Write, pulse or invert an output
robot.Rws.Io.SetSignalValue("EtherNetIP", "d652", "DO_01", 1);
robot.Rws.Io.PulseSignal("EtherNetIP", "d652", "DO_01", 1, pulses: 3);
robot.Rws.Io.InvertSignal("EtherNetIP", "d652", "DO_01", 1);

// Simulate a signal so a value can be forced without hardware
robot.Rws.Io.SetSignalState("EtherNetIP", "d652", "DI_01", simulated: true);
```

### Position and kinematics

```csharp
// Current Cartesian and joint position of a mechanical unit
RobTarget robTarget = robot.Rws.MotionSystem.GetRobTarget("ROB_1");
JointTarget jointTarget = robot.Rws.MotionSystem.GetJointTarget("ROB_1");

Console.WriteLine($"X={robTarget.X} Y={robTarget.Y} Z={robTarget.Z}");
Console.WriteLine($"J1={jointTarget.RobotAxes.Axis1} J2={jointTarget.RobotAxes.Axis2}");

// Convert a Cartesian pose to joint values
JointTarget joints = robot.Rws.MotionSystem.GetJointsFromCartesian("ROB_1", pose, externalAxes);

// Jog the robot
robot.Rws.MotionSystem.SetJoggingMechanicalUnit("ROB_1");
robot.Rws.MotionSystem.Jog(new RobotJoints { Axis1 = 5 }, changeCount: 0);
```

### Externally Guided Motion (EGM)

With EGM the controller sends the first message, when its RAPID program reaches an EGM instruction. The
application opens a UDP port and waits. The controller needs three things:

- the RobotWare option Externally Guided Motion;
- a UDP Unicast device in the system parameters (topic Communication), with the address of the PC and the
  port of the application, 6510 by default;
- a RAPID program that runs `EGMRunJoint`, `EGMRunPose`, `EGMMoveL` or `EGMStreamStart`. One module per use
  case is in the folder [`Resources/Rapid`](UnderAutomation.ABB.Showcase.Forms/Resources/Rapid) of the example
  application.

This example uses `EgmJointGuidance.mod`. It turns axis 1 by 5 degrees and back, at 10 degrees/s at most.
Make the first test in manual mode at reduced speed, with free space around the robot.

```csharp
using UnderAutomation.ABB.Egm;
using UnderAutomation.ABB.Motion;
using UnderAutomation.Robotics.Motion;

// EgmClient works alone. With AbbController, set parameters.Egm.Enable to true and use robot.Egm.
using (var egm = new EgmClient())
{
    egm.Connect("192.168.125.1");

    // Start the RAPID program now. The state is Guiding when the robot follows the PC.
    if (!egm.WaitForGuidance(30000)) throw new TimeoutException("The controller does not run EGM.");
    Console.WriteLine($"Position: {egm.LastFeedback.Joints.RobotAxes}");

    // Highest speed 10 deg/s, acceleration 50 deg/s2, jerk 250 deg/s3. The speed must stay below
    // \MaxSpeedDeviation of the RAPID program.
    egm.JointLimits = AbbMotion.CreateJointLimits(10, 50, 250);

    var start = AbbMotion.ToJointValues(egm.QueueEndJoints);
    var target = AbbMotion.ToJointValues(egm.QueueEndJoints);
    target.Values[0] += 5;

    Trajectory trajectory = new MotionPlanner(egm.JointLimits, null)
        .CreateJointPath(start)
        .MoveJoint(target, 100, AbbMotion.Fine())
        .MoveJoint(start, 100, AbbMotion.Fine())
        .Build();

    int motionId = egm.Enqueue(trajectory);
    egm.WaitForMotion(motionId, 20000);
}
```

`SetJointTarget` and `SetPoseTarget` give a target directly, without the planner. The event
`SetpointRequested` asks the application for one position at each cycle.

### Discover controllers

```csharp
// Finds the controllers of the local network and the virtual controllers of this machine.
// No connection is opened and no license is needed.
DiscoveredController[] found = AbbController.Discover();

foreach (var controller in found)
    Console.WriteLine($"{controller.SystemName} at {controller.Address}:{controller.Port}");

// ToConnectionParameters carries the address, the port, the scheme and the RWS version found
var robot = new AbbController();
robot.Connect(found[0].ToConnectionParameters());
```

### Controller and state

```csharp
ControllerIdentity id = robot.Rws.Controller.GetIdentity();
ControllerInfo info = robot.Rws.Controller.GetInfo();

OperationMode mode = robot.Rws.Panel.GetOperationMode();
ControllerState state = robot.Rws.Panel.GetControllerState();
int speedRatio = robot.Rws.Panel.GetSpeedRatio();

robot.Rws.Panel.SetSpeedRatio(50);
robot.Rws.Controller.SetClock(DateTime.Now);

bool hasOption = robot.Rws.Controller.HasOption("RobotWare-OS");
```

### Backup and restore

```csharp
robot.Rws.Controller.CreateBackup("HOME:/backups/2026-01-15");

CheckRestoreResult check = robot.Rws.Controller.CheckRestore("HOME:/backups/2026-01-15");
if (check.IsAccepted)
    robot.Rws.Controller.RestoreBackup("HOME:/backups/2026-01-15");
```

### File system

```csharp
DirectoryListing listing = robot.Rws.File.ListDirectory("HOME:/");
foreach (var dir in listing.Directories)
    Console.WriteLine(dir.Name);
foreach (var file in listing.Files)
    Console.WriteLine($"{file.Name} ({file.Size} bytes)");

robot.Rws.File.UploadFileFromPath("HOME:/mymodule.mod", @"C:\rapid\mymodule.mod");
robot.Rws.File.GetFileToDestination("HOME:/mymodule.mod", @"C:\backup\mymodule.mod");
string text = robot.Rws.File.GetFileAsText("HOME:/mymodule.mod");
robot.Rws.File.DeleteFile("HOME:/old.mod");
```

### Event log

```csharp
ElogMessage[] messages = robot.Rws.Elog.GetMessages(domain: 0, language: "en");
foreach (var m in messages)
    Console.WriteLine($"{m.Timestamp} {m.Title}");

robot.Rws.Elog.ClearAllMessages();
```

### Asynchronous methods

Every method has an async version on .NET Framework 4.5 and later.

```csharp
var identity = await robot.Rws.Controller.GetIdentityAsync(cancellationToken);
await robot.Rws.Io.SetSignalValueAsync("EtherNetIP", "d652", "DO_01", 1, cancellationToken);
```

## IRC5 and OmniCore, one API

ABB robots expose Robot Web Services in two versions. This SDK covers both. The same code runs on an
IRC5 and on an OmniCore. Only the connection parameters change.

| Controller | RobotWare | Robot Web Services | `RwsVersion` value |
| --- | --- | --- | --- |
| IRC5 | RobotWare 6 and earlier | RWS 1.0 | `RwsVersion.Irc5_V1_0` |
| OmniCore | RobotWare 7 and later | RWS 2.0 | `RwsVersion.OmniCore_V2_0` |

HTTP or HTTPS is a separate setting (`UseHttps`), independent of the controller generation.

## Shell sources

The folder [`UnderAutomation.Abb.ObfuscatedSources`](UnderAutomation.Abb.ObfuscatedSources) contains
every public type and member of the SDK, with its XML documentation. The bodies of the methods are
replaced by "Source is hidden". Use it to:

- browse the public API and its documentation on GitHub;
- jump to a definition from your code editor;
- see the structure of the code that is delivered with a source license.

The source license gives the complete source code of the library, with the Visual Studio solution. See
the [license page](https://underautomation.com/abb/documentation/license) of the documentation.

## Compatibility

| Target framework | Supported | Async methods |
| --- | --- | --- |
| .NET 10.0 / 9.0 / 8.0 / 6.0 / 5.0 | yes | yes |
| .NET Core 3.0 | yes | yes |
| .NET Standard 2.1 / 2.0 | yes | yes |
| .NET Framework 4.5 to 4.8 | yes | yes |
| .NET Framework 3.5 / 4.0 | yes | no (sync only) |

- **Operating systems:** Windows, Linux, macOS.
- **No native dependency**, no NuGet dependency.
- **Controllers:** IRC5, OmniCore, and their virtual controllers in RobotStudio.

## License

This SDK needs a commercial license. A 30-day trial starts at the first use, no key needed.

- License agreement: [underautomation.com/abb/eula](https://underautomation.com/abb/eula) and [License.md](License.md)
- Trial, license key and source license: [underautomation.com/abb/documentation/license](https://underautomation.com/abb/documentation/license)
- Prices and quote: [underautomation.com/abb](https://underautomation.com/abb)

## Support

- Documentation: [underautomation.com/abb/documentation](https://underautomation.com/abb/documentation)
- Issues: [GitHub Issues](https://github.com/underautomation/ABB.NET/issues)
- Contact: [underautomation.com/contact](https://underautomation.com/contact)
