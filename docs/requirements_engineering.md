# Requirements Engineering Document
## AR Indoor Navigation System (Prototype)

**Project:** ARNavAI - Indoor Navigation Using Augmented Reality  

---

## 1. Introduction

### 1.1 Purpose
This document specifies the requirements for an AR Indoor Navigation **prototype** designed to guide users within buildings. The system provides basic AR-based visual guidance with audio support.

### 1.2 Scope
The prototype will provide:
- **Destination selection** interface
- **AR camera view** with directional arrows
- **Audio guidance** (optional)
- **2D map display** showing route

### 1.3 Document Conventions
- **Shall**: Mandatory requirement
- **Should**: Recommended requirement
- **FR**: Functional Requirement
- **NFR**: Non-Functional Requirement

---

## 2. System Overview

### 2.1 Technology Stack
- **Unity AR Foundation** for cross-platform support
- **Visual SLAM** for tracking
- **QR codes** for position restoration
- **ZXing library** for QR scanning

### 2.2 Key Features
- Simple destination selection
- Real-time AR arrow guidance
- Optional audio instructions
- Small 2D map overlay

---

## 3. Functional Requirements

### 3.1 Destination Selection (FR-01)
- **FR-01.1**: The system **shall** provide a list of available destinations
- **FR-01.2**: User **shall** be able to select one destination to navigate to
- **FR-01.3**: The system **shall** start navigation after destination selection

### 3.2 AR Camera Display (FR-02)
- **FR-02.1**: The system **shall** display live camera feed
- **FR-02.2**: The system **shall** overlay directional arrows on camera view
- **FR-02.3**: Arrows **shall** point toward the next waypoint
- **FR-02.4**: The system **shall** update arrows based on user position

### 3.3 Audio Guidance (FR-03)
- **FR-03.1**: The system **shall** provide optional voice instructions
- **FR-03.2**: User **shall** be able to enable/disable audio guidance
- **FR-03.3**: Audio **shall** give basic directions (e.g., "Turn left," "Go straight")

### 3.4 2D Map Display (FR-04)
- **FR-04.1**: The system **shall** display a small 2D map on screen
- **FR-04.2**: Map **shall** show user's current position
- **FR-04.3**: Map **shall** show the target route
- **FR-04.4**: Map **shall** be visible alongside the AR view

### 3.5 Navigation Core (FR-05)
- **FR-05.1**: The system **shall** use QR codes for positioning
- **FR-05.2**: The system **shall** calculate basic path between waypoints
- **FR-05.3**: The system **shall** work with Unity AR Foundation
- **FR-05.4**: The system **shall** use Visual SLAM for tracking

### 3.6 Multi-Level Navigation (FR-06)
- **FR-06.1**: The system **shall** support navigation between different building levels
- **FR-06.2**: The system **shall** provide instructions for level transitions (elevator/stairs)
- **FR-06.3**: The system **shall** allow manual level confirmation
- **FR-06.4**: The system **shall** display current level information

---

## 4. Non-Functional Requirements

### 4.1 Technology Requirements (NFR-01)
- **NFR-01.1**: The system **shall** be built using Unity AR Foundation
- **NFR-01.2**: The system **shall** support Android via ARCore
- **NFR-01.3**: The system **shall** support iOS via ARKit
- **NFR-01.4**: The system **shall** use ZXing for QR code scanning

### 4.2 Basic Usability (NFR-02)
- **NFR-02.1**: Interface **shall** be simple and intuitive
- **NFR-02.2**: The system **shall** provide clear visual feedback
- **NFR-02.3**: Audio guidance **shall** be clear and understandable

### 4.3 Prototype Constraints (NFR-03)
- **NFR-03.1**: Focus on core functionality over performance optimization
- **NFR-03.2**: Testing in controlled indoor environment only
- **NFR-03.3**: Single-floor navigation only
- **NFR-03.4**: No advanced features (multi-floor, complex pathfinding)

---

## 5. System Constraints

### 5.1 Development Constraints
- **DC-01**: 3-week development timeline
- **DC-02**: Prototype focus - core functionality only
- **DC-03**: Testing in small, controlled environment
- **DC-04**: Performance optimization is secondary

### 5.2 Hardware Constraints
- **HC-01**: Standard smartphone only (camera + sensors)
- **HC-02**: No additional hardware required
- **HC-03**: QR codes for waypoint positioning

---

## 6. Requirements Prioritization

### 6.1 High Priority (Must-Have)
| ID | Requirement | Rationale |
|----|-------------|-----------|
| FR-01 | Destination selection | Core user interaction |
| FR-02 | AR camera with arrows | Core navigation functionality |
| FR-05 | QR code positioning | Essential for prototype |
| NFR-01 | Unity AR Foundation | Agreed technology stack |

### 6.2 Medium Priority (Should-Have)
| ID | Requirement | Rationale |
|----|-------------|-----------|
| FR-03 | Audio guidance | Accessibility enhancement |
| FR-04 | 2D map display | User orientation |

### 6.3 Low Priority (Nice-to-Have)
| ID | Requirement | Rationale |
|----|-------------|-----------|
| NFR-02 | Advanced usability | Future improvement |
| Performance optimization | Post-prototype enhancement |

---

## 8. Use Case Diagram

![Use Case Diagram](./diagrams/useCaseDiagram.png)

## 9. Validation Criteria

### 9.1 Prototype Success Criteria
- **Basic Navigation**: User can select destination and follow arrows
- **QR Code Scanning**: System can detect and use QR codes for positioning
- **AR Display**: Camera view shows with directional arrows
- **2D Map**: Small map displays user position and route
- **Audio**: Optional voice guidance works when enabled

### 9.2 Technical Validation
- **Unity AR Foundation**: Successfully integrated and working
- **Cross-Platform**: Runs on both Android and iOS
- **QR Integration**: ZXing library successfully detects QR codes
- **Basic Pathfinding**: Simple route calculation between waypoints