# ARNavAI - AR Indoor Navigation System

A complete AR Indoor Navigation system built with Unity AR Foundation, featuring backend integration, QR code positioning, AR arrow guidance, and voice instructions.

## 🎯 Features

### Core Navigation
- **Destination-First Flow**: Select your destination before scanning QR codes
- **Dynamic Graph Loading**: Waypoint data loaded from FastAPI backend server
- **QR Code Positioning**: Scan QR codes to determine your current location
- **AR Arrow Guidance**: Visual arrows in camera view showing direction and distance
- **Voice Instructions**: Text-to-speech guidance using UnrealSpeech API
- **Offline Capability**: Fallback to local data when server unavailable

### Technical Highlights
- **Cross-Platform**: Supports Android (ARCore) and iOS (ARKit)
- **Real-Time Updates**: Compass-based direction calculation
- **Pathfinding**: Shortest path calculation between waypoints
- **Backend Integration**: RESTful API communication with error handling
- **State Management**: Robust UI state transitions
- **Vertical Navigation**: Special indicators for stairs and elevators

## 🏗️ System Architecture

```
ARNavAI Components:
├── WaypointGraphManager    # Backend integration & graph loading
├── NavigationUI           # User interface & state management  
├── ARNavigator           # Core navigation logic & pathfinding
├── QRScanner            # QR code detection & position setting
├── ARArrow              # AR visualization & direction display
└── UnrealSpeechTTS      # Voice guidance & audio synthesis
```

## 🚀 Quick Start

### Prerequisites
- Unity 2023.3 or newer
- AR Foundation package
- ZXing.Net library
- Android device with ARCore support OR iOS device with ARKit support

### Installation
1. Clone the repository
2. Open project in Unity 2023.3+
3. Install required packages via Package Manager
4. Build and deploy to your AR-capable device

### Usage Flow
1. **Launch App**: Open ARNavAI on your device
2. **Wait for Loading**: System loads waypoint data from backend
3. **Select Destination**: Choose where you want to go from dropdown
4. **Scan QR Code**: Point camera at a QR code to set your position
5. **Follow Arrows**: AR arrows appear showing direction to destination
6. **Listen for Instructions**: Voice guidance provides step-by-step directions
7. **Reach Destination**: Navigation completes when you arrive

## 🔧 Technical Implementation

### Backend Integration
- **API Endpoint**: `https://fastapi-app-v1-0.onrender.com/api/graph`
- **Data Format**: JSON with waypoints and connections arrays
- **Fallback Strategy**: Local hardcoded data when server unavailable
- **Error Handling**: Network timeouts and response validation

### Navigation System
- **Pathfinding**: Dijkstra's algorithm for shortest path calculation
- **Direction Calculation**: Device compass integration for accurate bearing
- **Arrow Positioning**: AR space positioning relative to camera and target
- **Voice Synthesis**: UnrealSpeech API for natural-sounding instructions

### Core Classes

#### WaypointGraphManager
```csharp
// Manages dynamic loading of waypoint data
public class WaypointGraphManager : MonoBehaviour
{
    public void LoadGraphFromServer()           // Fetches from API
    public void BuildGraphFromData()            // Constructs graph
    public WaypointGraphNode GetNodeByQRCode()  // QR to waypoint mapping
}
```

#### ARNavigator  
```csharp
// Core navigation logic and AR arrow management
public class ARNavigator : MonoBehaviour
{
    public void StartNavigation(string targetId)     // Begin navigation
    public List<WaypointGraphNode> FindPath()        // Calculate route
    public void CreateOrUpdateArrow()                // Display AR arrows
}
```

#### NavigationUI
```csharp
// User interface and state management
public class NavigationUI : MonoBehaviour
{
    public void PopulateDestinations()           // Fill destination dropdown
    public void HandleQRCodeScanned()           // Process QR detection
    public void SetUIState(UIState state)       // Manage interface states
}
```

## 📱 User Experience

### Navigation States
1. **Loading**: "Loading navigation data from server..."
2. **Destination Selection**: "Choose your destination from the list"
3. **QR Scanning**: "Scan a QR code to set your current position"
4. **Navigating**: AR arrows with voice guidance active
5. **Completed**: "You have arrived at your destination"

### Visual Indicators
- **Green Arrows**: Standard horizontal movement
- **Blue Arrows**: Vertical movement (stairs/elevators)
- **Compass Integration**: Arrows point in correct direction regardless of phone orientation
- **Distance Display**: Shows remaining distance to destination

## 🔧 Configuration

### Backend Server
The system connects to a FastAPI backend server that provides waypoint graph data:

**Response Format:**
```json
{
  "waypoints": [
    {
      "id": "entrance",
      "name": "Main Entrance", 
      "qrCodeValue": "entrance_qr",
      "position": {"x": 0, "y": 0, "z": 0}
    }
  ],
  "connections": [
    {
      "fromWaypointId": "entrance",
      "toWaypointId": "lobby", 
      "distance": 10.5,
      "angleFromNorth": 90,
      "description": "Walk straight ahead"
    }
  ]
}
```

### Local Fallback
If the server is unavailable, the system automatically falls back to hardcoded waypoint data defined in `WaypointGraphManager.cs`.

## 🎮 Controls

- **Destination Dropdown**: Select where you want to navigate
- **Start Navigation Button**: Begin navigation after selecting destination
- **Stop Navigation Button**: Cancel current navigation
- **QR Scanner**: Automatically activated when positioning needed

## 🔊 Audio System

### Voice Instructions
- **UnrealSpeech TTS API**: High-quality text-to-speech synthesis
- **Contextual Guidance**: "Turn left and walk 15 meters"
- **Arrival Notifications**: "You have arrived at your destination"
- **Error Handling**: Graceful fallback when API unavailable

### Audio Settings
- Voice guidance can be enabled/disabled
- Volume controlled by device settings
- Clear, natural-sounding instructions

## 🐛 Troubleshooting

### Common Issues
1. **Arrows not appearing**: Ensure you've selected a destination before scanning QR codes
2. **QR code not detected**: Ensure good lighting and hold camera steady
3. **No voice guidance**: Check internet connection for TTS API
4. **Navigation not starting**: Verify valid QR code and destination selection

### Error Recovery
- **Network errors**: Automatic fallback to local waypoint data
- **Invalid QR codes**: Clear error messages with retry instructions
- **TTS failures**: Navigation continues with visual guidance only
- **Compass issues**: Manual direction indicators available

## 📋 System Requirements

### Device Requirements
- **Android**: Version 7.0+ with ARCore support
- **iOS**: Version 11.0+ with ARKit support
- **Camera**: Rear-facing camera for AR and QR scanning
- **Sensors**: Compass/magnetometer for direction detection
- **Network**: Internet connection for backend data and voice synthesis

### Performance
- **AR Tracking**: 30 FPS minimum for smooth arrow display
- **QR Detection**: Sub-2 second response time
- **Voice Synthesis**: 3-5 second generation time
- **Graph Loading**: Under 10 seconds from server

## 🚀 Deployment

### Build Configuration
- **Unity Version**: 2023.3 or newer
- **AR Foundation**: Latest stable version
- **Build Target**: Android APK or iOS App
- **Deployment**: `build.apk` ready for Android installation

### Server Deployment
- **Backend**: FastAPI server deployed on Render.com
- **Endpoint**: Publicly accessible REST API
- **Monitoring**: Health checks and error logging
- **Scalability**: Auto-scaling based on usage

## 📈 Future Enhancements

### Potential Improvements
- **GPS Integration**: Outdoor positioning support
- **Visual SLAM**: Camera-based positioning without QR codes
- **Multi-Language**: Voice instructions in multiple languages
- **Accessibility**: Enhanced features for visually impaired users
- **Analytics**: User navigation patterns and optimization

### Architecture Extensions
- **Real-time Updates**: Live waypoint data synchronization
- **User Accounts**: Personalized navigation preferences
- **Crowd Navigation**: Multi-user pathfinding optimization
- **Emergency Features**: Emergency exit routing

## 📚 Documentation

### 📅 Planification

#### Requirements Engineering
[Requirements Document](./docs/requirementsEngineering.md)

#### Development Plan
[Development Plan](./docs/developmentPlan.md)

### 📊 Diagrams
#### Use Case Diagram
![Use Case Diagram](./docs/diagrams/useCaseDiagram.png)

#### Class Diagram
![Class Diagram](./docs/diagrams/classDiagram.png)

## 📄 License

This project is developed for educational and demonstration purposes. Please ensure proper licensing for production use of third-party APIs and libraries.

## 🎥 DEMO

Please click the thumbnail image to watch the YouTube video:

[![ARNavAI Demo](https://img.youtube.com/vi/i4BgtZPBjmY/0.jpg)](https://www.youtube.com/watch?v=i4BgtZPBjmY)


---

**Built with Unity 2023.3 • AR Foundation • FastAPI • UnrealSpeech TTS**
