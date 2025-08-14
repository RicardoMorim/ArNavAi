# Requirements Engineering Document
## AR Indoor Navigation System (ARNavAI)

**Project:** ARNavAI - Indoor Navigation Using Augmented Reality with Backend Integration

---

## 1. Introduction

### 1.1 Purpose
This document specifies the requirements for ARNavAI, an AR Indoor Navigation system designed to guide users within buildings using augmented reality arrows, voice instructions, and backend-driven waypoint data.

### 1.2 Scope
The system provides:
- **Destination-first navigation flow** with QR code positioning
- **Dynamic waypoint graph loading** from backend server
- **AR arrow visualization** with compass-based direction
- **Voice guidance** using UnrealSpeech TTS API
- **Fallback mechanisms** for offline operation

### 1.3 Document Conventions
- **Shall**: Mandatory requirement
- **Should**: Recommended requirement
- **FR**: Functional Requirement
- **NFR**: Non-Functional Requirement

---

## 2. System Overview

### 2.1 Technology Stack
- **Unity 2023.3** with AR Foundation for cross-platform AR
- **ZXing library** for QR code scanning
- **UnrealSpeech TTS API** for voice guidance
- **FastAPI backend** for waypoint data management
- **Compass integration** for direction detection

### 2.2 Architecture Components
- **WaypointGraphManager**: Dynamic graph loading from backend
- **ARNavigator**: Core navigation logic with pathfinding
- **NavigationUI**: State-based user interface management
- **QRScanner**: Position detection via QR codes
- **ARArrow**: AR visualization with direction indicators
- **UnrealSpeechTTS**: Voice instruction synthesis

---

## 3. Functional Requirements

### 3.1 Graph Data Management (FR-01)
- **FR-01.1**: The system **shall** load waypoint graph data from backend server
- **FR-01.2**: The system **shall** provide fallback to local data if server unavailable
- **FR-01.3**: The system **shall** parse waypoint nodes and connections from JSON
- **FR-01.4**: The system **shall** build navigable graph structure from server response

### 3.2 Destination Selection Flow (FR-02)
- **FR-02.1**: The system **shall** display available destinations after graph loading
- **FR-02.2**: User **shall** select destination before scanning QR codes
- **FR-02.3**: The system **shall** populate dropdown with destination names
- **FR-02.4**: The system **shall** validate destination selection before proceeding

### 3.3 Position Detection (FR-03)
- **FR-03.1**: The system **shall** use QR codes to determine user position
- **FR-03.2**: The system **shall** map QR code values to waypoint nodes
- **FR-03.3**: The system **shall** provide scanning instructions to users
- **FR-03.4**: The system **shall** validate QR codes against known waypoints

### 3.4 Navigation Logic (FR-04)
- **FR-04.1**: The system **shall** calculate shortest path between waypoints
- **FR-04.2**: The system **shall** use compass data for direction calculation
- **FR-04.3**: The system **shall** update navigation state based on current position
- **FR-04.4**: The system **shall** handle navigation completion and restarts

### 3.5 AR Visualization (FR-05)
- **FR-05.1**: The system **shall** display AR arrows pointing to next waypoint
- **FR-05.2**: The system **shall** show different arrow styles for vertical movement
- **FR-05.3**: The system **shall** position arrows based on compass direction
- **FR-05.4**: The system **shall** update arrow visibility based on navigation state

### 3.6 Voice Guidance (FR-06)
- **FR-06.1**: The system **shall** provide voice instructions using TTS
- **FR-06.2**: The system **shall** use UnrealSpeech API for speech synthesis
- **FR-06.3**: The system **shall** generate contextual navigation instructions
- **FR-06.4**: The system **shall** handle TTS errors gracefully

### 3.7 User Interface Management (FR-07)
- **FR-07.1**: The system **shall** manage UI states (loading, selecting, navigating)
- **FR-07.2**: The system **shall** provide clear status messages to users
- **FR-07.3**: The system **shall** allow users to stop and restart navigation
- **FR-07.4**: The system **shall** handle state transitions between UI modes

---

## 4. Non-Functional Requirements

### 4.1 Technology Requirements (NFR-01)
- **NFR-01.1**: The system **shall** be built using Unity 2023.3 or newer
- **NFR-01.2**: The system **shall** support Android via ARCore
- **NFR-01.3**: The system **shall** support iOS via ARKit
- **NFR-01.4**: The system **shall** integrate with FastAPI backend server

### 4.2 Performance Requirements (NFR-02)
- **NFR-02.1**: Graph loading **shall** complete within 10 seconds
- **NFR-02.2**: QR code detection **shall** respond within 2 seconds
- **NFR-02.3**: AR arrow updates **shall** maintain 30 FPS minimum
- **NFR-02.4**: Voice synthesis **shall** complete within 5 seconds

### 4.3 Reliability Requirements (NFR-03)
- **NFR-03.1**: The system **shall** function offline with fallback data
- **NFR-03.2**: The system **shall** handle network timeouts gracefully
- **NFR-03.3**: The system **shall** recover from TTS API failures
- **NFR-03.4**: The system **shall** validate all server responses

### 4.4 Usability Requirements (NFR-04)
- **NFR-04.1**: Interface **shall** follow destination-first user flow
- **NFR-04.2**: The system **shall** provide clear error messages
- **NFR-04.3**: Navigation instructions **shall** be contextually relevant
- **NFR-04.4**: AR arrows **shall** be clearly visible in various lighting

---

## 5. System Architecture

### 5.1 Backend Integration
- **Backend Endpoint**: https://fastapi-app-v1-0.onrender.com/api/graph
- **Response Format**: JSON with waypoints and connections arrays
- **Fallback Strategy**: Local hardcoded data when server unavailable
- **Request Timeout**: 10 seconds maximum

### 5.2 Navigation Flow
1. **Graph Loading**: WaypointGraphManager loads from backend
2. **Destination Selection**: User chooses target from dropdown
3. **QR Scanning**: User scans QR code for position
4. **Navigation Start**: ARNavigator calculates path and starts guidance
5. **AR Display**: ARArrow shows direction with voice instructions
6. **Completion**: Navigation ends when destination reached

### 5.3 State Management
- **Loading State**: Graph data being retrieved
- **Selection State**: User choosing destination
- **Scanning State**: QR code detection active
- **Navigating State**: Active navigation with AR arrows
- **Error States**: Network failures, invalid QR codes, etc.

---

## 6. Technical Specifications

### 6.1 Waypoint Graph Structure
```csharp
class WaypointGraphNode {
    string id;
    string qrCodeValue;
    Vector3 position;
    List<WaypointConnection> connections;
    string name;
    string description;
}

class WaypointConnection {
    string toWaypointId;
    float distance;
    float angleFromNorth;
    string description;
    bool IsVertical;
}
```

### 6.2 API Integration
- **Endpoint**: GET /api/graph
- **Response Structure**: GraphResponse with waypoints[] and connections[]
- **Error Handling**: Timeout, network errors, invalid JSON
- **Caching**: Local fallback data for offline operation

---

## 7. Requirements Prioritization

### 7.1 Critical (Must-Have)
| ID | Requirement | Implementation Status |
|----|-------------|----------------------|
| FR-01 | Backend graph loading | ✅ Completed |
| FR-02 | Destination selection | ✅ Completed |
| FR-03 | QR code positioning | ✅ Completed |
| FR-04 | Navigation logic | ✅ Completed |
| FR-05 | AR arrow display | ✅ Completed |

### 7.2 Important (Should-Have)
| ID | Requirement | Implementation Status |
|----|-------------|----------------------|
| FR-06 | Voice guidance | ✅ Completed |
| FR-07 | UI state management | ✅ Completed |
| NFR-03 | Reliability features | ✅ Completed |

### 7.3 Enhancement (Nice-to-Have)
| ID | Requirement | Implementation Status |
|----|-------------|----------------------|
| NFR-02 | Performance optimization | 🔄 Ongoing |
| NFR-04 | Advanced usability | 🔄 Ongoing |

---

## 8. Validation Criteria

### 8.1 System Success Criteria
- **✅ Graph Loading**: System successfully loads waypoint data from backend
- **✅ Destination Flow**: User can select destination before scanning
- **✅ Position Detection**: QR codes correctly identify user location
- **✅ Navigation**: AR arrows guide user along calculated path
- **✅ Voice Guidance**: TTS provides clear navigation instructions
- **✅ Fallback**: System works offline with local data

### 8.2 Technical Validation
- **✅ Unity Integration**: AR Foundation working across platforms
- **✅ Backend Communication**: Successful API calls to FastAPI server
- **✅ QR Integration**: ZXing library detects codes reliably
- **✅ Compass Integration**: Direction calculation using device compass
- **✅ TTS Integration**: UnrealSpeech API synthesis working
- **✅ State Management**: Proper UI state transitions

---

## 9. Implementation Notes

### 9.1 Key Design Decisions
- **Destination-First Flow**: Resolved arrow spawning issues
- **Backend Integration**: Eliminates hardcoded waypoint data
- **Compass Usage**: Provides accurate directional guidance
- **Fallback Strategy**: Ensures offline functionality
- **Event-Driven Architecture**: Proper component communication

### 9.2 Known Limitations
- Requires QR codes for positioning (no GPS/SLAM positioning)
- TTS requires internet connection for speech synthesis
- AR tracking quality depends on device and environment
- Backend dependency for updated waypoint data