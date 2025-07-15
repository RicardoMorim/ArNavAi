# https://www.mdpi.com/1424-8220/16/1/17

## Mobile APP

### Android Navigation Application

The mobile application serves as an AR navigation assistant for large indoor environments such as airports, implementing a hybrid tracking system for real-time 6-DOF pose estimation with centimeter-level accuracy.

#### Key Technical Features
- **Platform**: Android smartphones (tested on Samsung Note 2014 Edition with Exynos 5 Octa processor)
- **Hybrid Tracking System**: Combines 2D visual feature tracking, adapted visual SLAM, and IMU fallback mechanisms
- **Local Processing**: All computation performed on-device without continuous network dependency
- **Performance Optimization**: Multi-threaded architecture maintaining 20-25 fps during active tracking

#### Implementation Characteristics
- **Real-time 6-DOF Estimation**: Centimeter-precision positioning and orientation tracking
- **Dynamic Map Loading**: Smaller reference maps loaded progressively to minimize initialization times
- **Adaptive Tracking Fallback**: Heuristic switching between tracking solutions with IMU backup for short distances
- **Visual AR Overlay**: Navigation arrows and location-based information rendered over live camera feed



#### Performance Metrics
- **Frame Rate**: 20-25 fps during normal operation, minimum 15 fps in worst-case scenarios
- **Tracking Solutions**: Parallel processing of multiple tracking threads for camera flow and feature matching
- **Real-world Validation**: Demonstrated robust performance at Vienna International Airport

## Current Challenges in AR Navigation Systems

### Technical Limitations
- **Tracking accuracy** - GPS precision limitations in indoor/urban environments
- **Real-time processing** - Computational constraints for mobile devices
- **Sensor fusion** - Integration of multiple sensor data streams
- **Occlusion handling** - Virtual objects visibility in complex environments

### User Experience Issues
- **Calibration complexity** - Initial setup and ongoing maintenance
- **Visual fatigue** - Extended use comfort and ergonomics
- **Contextual awareness** - Appropriate information display timing
- **Interface design** - Intuitive interaction paradigms

### Environmental Constraints
- **Lighting conditions** - Performance variation across different illumination
- **Dynamic environments** - Adaptation to changing surroundings
- **Scale variations** - Effectiveness across different spatial scales
- **Multi-platform compatibility** - Consistent experience across devices

### Safety and Reliability
- **Error propagation** - Impact of accumulated positioning errors
- **Fail-safe mechanisms** - System behavior during component failures
- **Privacy concerns** - Location data handling and user consent
- **Standardization gaps** - Lack of unified protocols and frameworks




### Technologies used

- **Standard Mobile Device Sensors**: IMU (Inertial Measurement Unit), RGB Camera.

- **Hybrid Visual Tracking technologies**: SLAM Algorithm (Simultaneous Localization and Mapping) with Metaio SDK implementation.

    - For big environments, the researchers implemented a new algorithm to generate multiple smaller reference maps. Each sub-map is limited to 2000 caracteristics to avoid deviations.
    - **Matlab Calibration Toolbox** was used to calibrate the camera and IMU sensors.
    - **Iterative Closest Point (ICP)** used algorithm for sub-map alignment.
    - The sub-map scale was defined with a artificial fiducial marker placed during the initial mapping phase.

- **2D Caracteristics Markers**: Used as a secondary tracking method

    - That includes the tracking of texturized surfaces existing in public environments, such as signals or ads that are permanent and not subject to change. Its identification also used the Metaio SDK.
    - These markers are crucial for the initial position location of the device if there's no previous knowledge of the location.
    
- **Software Architecture and Work Flow**:

    - The system operates with local processing on the mobile device, avoiding the need for continuous network connectivity.
    - The concept of tracking is divided into two main segments: **Mapping (Offline Map Generation)** and **Tracking (Online Mobile Tracking)**.
    - The module of mobile tracking executes in two paralel threads, one for each visual tracking (SLAM 3D and 2D Markers).
    - A fallback heuristic was implemented to decide which tracking technology is most adequate in each situation e to stop/start the different methods (including the IMU).
    - For the environment mapping e content placement, Unity 3D was adapted as a interface for map edition and 3D model placement for AR ends.

- **Mapping Hardware**:

    - For the Mapping phase a **Computational Vision Camera USB 3.0 (IDS-UI337)** connected to a high performance laptop was used.
    - The cheaper alternative, the **IDS-UI_3251LE_M_GL** camera, was also tested and achieve similar results.



# https://ieeexplore.ieee.org/stamp/stamp.jsp?tp=&arnumber=9776502

## Indoor Navigation System for AR

### Mobile AR Navigation System

The mobile AR navigation system provides comprehensive real-time guidance capabilities for indoor emergency evacuation scenarios, incorporating advanced AR visualization and dynamic route optimization.

#### Core Navigation Features
- **Real-time Orientation**: Application provides users with live location information within the building, disaster areas (DA), predicted disaster areas (DPA), and evacuation paths
- **Dynamic Updates**: Escape routes and disaster information are updated in real-time whenever disaster context changes
- **Augmented Reality (AR)**: Android smartphone implementation offers intuitive and user-friendly real-time visualization using AR technology to display various guidance information

#### Visualization Capabilities
- **3D and 2D Presentation**: Evacuation guidance is presented to users in both 3D and 2D formats
    - **3D View**: AR arrows guide users toward exit directions
    - **2D Map**: Provides overview of current location, traveled path, and upcoming route
- **Evacuation Labels**: Optimal shortest-time path is guided by evacuation labels displayed successively at recommended exits for easy directional following

#### Technical Implementation
- **Building Map Integration**: Users download application with building map upon entering the facility
- **Signal Processing**: User smartphones receive signals from beacon nodes (edge devices) and perform filtering to remove noise from sampled signals (e.g., using Exponentially Weighted Moving Average - EWMA filter) before transmitting observed RSSI (Received Signal Strength Indication) values to server




#### Implementation Characteristics
- **System Components**: The application is part of a larger system that includes edge devices (for beacon signal generation and detection data transmission), a server (for disaster prediction and optimal escape route derivation), and the smartphone application (for AR-based navigation)
- **Platform**: AR implementation was performed on Android smartphone
- **Software Development**: The AR navigation application was implemented using Unity programming
- **Interface Features**: The application interface includes buttons at the bottom of the screen that activate functions such as receiving BLE beacon signals, starting filtering, and performing 2D/3D AR navigation

#### Performance Metrics
**Positioning Accuracy** (primarily related to user location precision, which is a key application feature):
- **Cell Positioning Precision**:
    - For the training dataset, cell positioning accuracy was greater than 98%
    - For the test dataset, accuracy was 83%
    - Even in cases of incorrect localization in the test dataset, more than 95% of user-derived positions were estimated to a cell directly adjacent to the true target cell
    - Average distance from cell center to target cell was approximately 0.71 m
    - EWMA filter application improved positioning accuracy by approximately 13% for the test dataset
    - Localization with a cell size of 3m × 3m provided sufficient accuracy for user guidance

**Evacuation Route Derivation Performance** (implies the application's ability to guide users):
- The sum of discounted rewards converges to the optimal value around the 70th episode
- Dynamic adaptation capability to disaster changes was demonstrated: for 200 people, convergence speed for dynamic changes in disaster state was much faster (53 episodes and 0.65s) than initial learning (180 episodes and 5.6s)


## Challenges of AR navigation Systems




### Limitations and Challenges of Existing Systems

#### Location Estimation and Orientation Difficulties
- **Complex Internal Structure Navigation**: In large buildings, users are unfamiliar with complex internal layouts, making it difficult to estimate current location and hindering rapid, safe evacuations during emergencies
- **Indoor Positioning Accuracy**: Difficulty in precise indoor location estimation affects overall system reliability

#### Dynamic Environment Adaptation
- **Static Emergency Systems**: Many existing emergency monitoring and guidance systems rely on emergency announcements, text messages, or emergency lighting, but "may not guarantee safe and rapid evacuation because they do not capture constantly changing disaster environments and optimal escape methods according to individual locations"
- **Real-time Adaptability**: Systems struggle to adapt to changing disaster scenarios and environmental conditions

#### Path Planning Method Limitations
- **Fixed Criteria Dependencies**: Most existing methods rely on fixed criteria and formulas for risk and distance assessment
- **Multi-floor Building Limitations**: Many are not applicable to 3D multi-story buildings with multiple exits and have very limited functionality for capturing dynamic disaster scenarios
- **Complex Model Constraints**: More complex models (considering architecture, hazards, social behavior) typically include excessive or unrealistic assumptions and variables. Small real-time environmental changes may require "the modeling, calculation, or learning process to be repeated entirely"
- **Parameter Complexity**: Accurately characterizing indoor environments, hazards, and social behaviors requires "a large number of parameters to be defined and determined in real-time"

#### Specific System Limitations
- **Probabilistic Analysis Inaccuracy**: Previous systems were limited because "the accuracy of probabilistic analysis and occupant density at each location were not considered"
- **Photography-based Location Estimation**: Methods using room number images for location estimation are "difficult to apply in real situations if there is no light or characteristic location tags nearby"
- **Signal Strength-based Positioning**: Systems estimating user position based on strongest beacon signal can result in "imprecise position estimation"

#### Computational and Performance Challenges
- **High Computational Cost**: Using Dijkstra's algorithm required "the entire calculation to be repeated each time the environment or conditions changed"
- **Real-time Processing Demands**: Real-time graph modeling of situations and deriving optimal individual solutions for complex buildings with many users "may require high computational cost"
- **Reconstruction Requirements**: Any change in individual movement patterns or environment due to disaster may require "all graph modeling and optimal path calculation to be reconstructed"

#### Machine Learning and Data Challenges
- **Reinforcement Learning Convergence**: Learning optimal routing paths through exploration of various paths using RL in real environments "requires convergence of many trials for the best action selection policy, making it difficult to establish a quick and immediate route"
- **Massive Data Requirements**: "It is very difficult or impossible to obtain sufficiently massive amounts of fire propagation data in advance at various disaster starting points within a building. Therefore, learning techniques that require large amounts of disaster data, such as deep learning, are not appropriate for this function"
- **Predictive Model Adaptation**: Existing methods may have "limitations in adapting the predictive model to temporal and spatial environmental changes"

#### Signal Processing and Hardware Issues
- **RSSI Signal Noise**: User smartphones must perform "filtering to remove noise from sampled signals generated by various elements within the building" before transmitting RSSI values
- **Sensor and Edge Device Failures**: "Sensor or edge device failure can affect connectivity and cause network partitioning into multiple disjoint segments, restricting many nodes from transmitting their data to the destination node"
- **Inaccurate User Location**: "Edge device failure can also cause imprecise user location"

### Challenges and Potential Limitations of Current Systems

#### Scalability and Cost Management
- **Cell Size vs. Cost Trade-off**: "The smaller the unit cell size, the higher the labeling cost and training cost would be." A 3m x 3m cell size was determined sufficient for user guidance, balancing accuracy and cost
- **Large Environment Scalability**: To ensure scalability in "large and complex indoor environments," additional research on "structural zone-based clustering using multiple servers, as well as federated learning using data or model parallelism approaches, should be performed as future study"
- **Training Cost and Communication Overhead**: Future studies aim to "contribute to effectively managing training costs, reducing communication overhead in the learning process, and enabling faster reactions in disaster situations"

#### Network Reliability and Fault Tolerance
- **Connectivity Restoration**: "Therefore, network connectivity and coverage restoration is of utmost importance. Research on fault-tolerant node deployment and operation is also needed"
- **System Resilience**: Need for robust fail-safe mechanisms to maintain functionality during component failures

# https://mdpi.com/2673-7426/4/3/87

## AR Platform for Indoor Navigation: New Potential Approach Extensible to Older People with Cognitive Impairment (2024)

### Mobile AR Navigation System for Elderly Users

The AR platform specifically targets elderly users with Mild Cognitive Impairment (MCI) to reduce caregiver workload and improve safety in indoor navigation scenarios.

#### Key Technical Features
- **Platform**: Unity Vuforia Platform with Matterport Capture (v2.31.3) for 3D digital twins
- **Pathfinding Algorithm**: NavMesh algorithm for optimal route calculation
- **Test Device**: Xiaomi Redmi Note 11 Pro 5G smartphone
- **Target Environment**: Indoor settings like nursing homes and multi-story buildings

#### Implementation Characteristics
- **3D Digital Twin Integration**: Uses detailed 3D models of indoor environments for precise navigation
- **Accessibility Focus**: Designed with simplified interfaces for users with cognitive impairments
- **Real-time Navigation**: Provides step-by-step guidance with visual and audio cues

#### Performance Metrics
- **Positioning Accuracy**: 2% error rate in reaching destinations with model error of ~10 cm
- **User Evaluation Scores**: 
  - Functionality: 4.86/5
  - Usability: 4.71/5
  - Utility: 4.57/5
- **Test Environment**: University of Reggio Calabria labs with 7 staff members, 20 replications

#### Current Challenges and Limitations
- **Limited Statistical Analysis**: Requires more extensive testing with MCI patients
- **Ethical Approvals**: Needs further real-world testing with proper ethical clearances
- **Multi-story Support**: Future expansion needed for complex multi-floor buildings

# https://mdpi.com/1424-8220/20/20/5890

## ARBIN: Augmented Reality-Based Indoor Navigation System (2020)

### Mobile AR Navigation for Large Buildings

The ARBIN system addresses navigation challenges in large buildings like hospitals, airports, and train stations, focusing on overcoming limitations of traditional 2D maps.

#### Key Technical Features
- **Platform**: ARKit with Unity development environment
- **Positioning Technology**: Lbeacons (BLE-based positioning system)
- **Test Devices**: Samsung Galaxy S10e, Sony Xperia XZ Premium
- **Target Environments**: Multi-floor large buildings (hospitals, airports, train stations)

#### Implementation Characteristics
- **Beacon-based Positioning**: Uses Lbeacons for 3-5m accuracy indoor positioning
- **Multi-floor Support**: Designed for complex multi-story navigation scenarios
- **Real-time AR Guidance**: Provides directional indicators through AR overlay
- **Scalable Architecture**: Supports large-scale deployments in institutional settings

#### Performance Metrics
- **In-house Testing**: 92.5% success rate (37/40 test cases) with correct directional indicators
  - Test Environment: 250 m², 10 Lbeacons, 3 floors
- **Field Trials**: 97% "moderate" user feedback (35/36 participants)
  - Location: National Taiwan University Hospital YunLin Branch
  - Coverage: 1800 m², 35 Lbeacons, 2 floors
  - Positioning Accuracy: 3–5 m

#### Current Challenges and Limitations
- **Beacon Dependency**: Accuracy depends on proper beacon placement and maintenance
- **High Battery Consumption**: Significant power drain from AR processing and sensor usage
- **Limited Multi-story Testing**: Requires more extensive testing across different building types
- **Hardware Costs**: BLE beacon installation and maintenance expenses ($10–20 per beacon)

# https://pmc.ncbi.nlm.nih.gov/articles/PMC8401022/

## Indoor Navigation Methodology Integrating Augmented Reality and Semantic Web (2021)

### Mobile AR Navigation with Semantic Web Integration

The system combines AR navigation with Semantic Web technologies for platform-independent data management in university buildings.

#### Key Technical Features
- **Platform**: Unity 3D with AR Foundation framework
- **Semantic Web**: Ontology, RDF, SPARQL for data management
- **Positioning**: QR codes with ZXing library for scanning
- **Target Environment**: University buildings and educational institutions

#### Implementation Characteristics
- **Platform-Independent**: Uses Semantic Web for cross-platform data compatibility
- **QR Code Positioning**: Low-cost positioning solution without hardware infrastructure
- **Knowledge Base**: Server-based semantic data management
- **Real-time Processing**: On-device AR rendering with server knowledge queries

#### Performance Metrics
- **University Building Test**: 679 m², 93 nodes
  - QR Scan Accuracy: 96.8%
  - Average Offset: 3.82 m
- **Cinvestav Building Test**: 1600 m², 109 nodes
  - QR Scan Accuracy: 100%
  - Average Offset: 1.23 m
- **Navigation Efficiency**: Faster navigation time in 3/6 test tasks
- **User Satisfaction**: 4–5 average rating on Likert scales

#### Current Challenges and Limitations
- **Illumination Dependency**: AR performance affected by lighting conditions
- **High Battery Drain**: Significant power consumption from AR processing
- **Server Dependency**: Requires network connection for knowledge base access
- **QR Code Placement**: Physical placement and maintenance of QR codes needed

# https://sciencedirect.com/science/article/pii/S1226798824051511

## BIM and AR-based Indoor Navigation System for Pedestrians on Smartphones (2024)

### Mobile AR Navigation Using Building Information Models

The system leverages BIM (Building Information Modeling) for cost-effective pedestrian navigation in indoor environments.

#### Key Technical Features
- **Platform**: BIM integration with AR rendering capabilities
- **Navigation Algorithm**: IARA (Inertial AR Algorithm) for path planning
- **Positioning**: Inertial navigation system with smartphone sensors
- **Target Environment**: Indoor pedestrian navigation in BIM-modeled buildings

#### Implementation Characteristics
- **BIM Integration**: Uses detailed 3D building models for navigation context
- **3D to 2D Mapping**: Converts 3D model space to 2D navigation paths
- **Inertial Navigation**: Relies on smartphone accelerometers and gyroscopes
- **Cost-effective Approach**: Reduces infrastructure requirements through BIM usage

#### Performance Metrics
- **System Stability**: Demonstrated stable performance in test scenarios
- **Pedestrian Needs**: Successfully meets basic pedestrian navigation requirements
- **Real-world Testing**: Validated in specific indoor environments

#### Current Challenges and Limitations
- **High Implementation Costs**: BIM model creation requires significant investment
- **Inertial Drift**: Accuracy degradation over time with inertial-only positioning
- **Professional Modeling**: Requires specialized expertise for BIM development
- **Limited Scalability**: Cost barriers for smaller institutions

# Commercial Solutions Overview

## Google Maps Indoor Live View

### Commercial AR Navigation Platform

Google's AR-based indoor navigation solution for select public spaces, expanding the Live View feature to indoor environments.

#### Key Features
- **Launch**: March 2021 with continued expansions
- **Coverage**: Airports, shopping malls, transit stations
- **Notable Expansions**: Sydney Airport (November 2023), Japan transit stations (July 2021)
- **Technology**: AR overlay on camera feed with pre-mapped indoor environments

#### Implementation Characteristics
- **Target Environments**: Public spaces (airports, malls, transit hubs)
- **User Experience**: Free for end users with intuitive AR interface
- **Infrastructure**: Requires partnership with Google for map inclusion
- **Platform**: Available on Android and iOS devices

#### Current Limitations
- **Limited Coverage**: Only available in select locations
- **Internet Dependency**: Requires continuous network connectivity
- **Partnership Required**: Buildings must partner with Google for inclusion
- **Pricing**: Business partnership pricing undisclosed

## Navigine AR Indoor Navigation

### Commercial AR Navigation Solution

Navigine provides comprehensive AR-based indoor navigation using QR codes and digital maps for various industries.

#### Key Features
- **Positioning**: QR codes for initial positioning with digital maps
- **Industries**: Retail, museums, universities, hospitals
- **Reported Impact**: 45% reduction in information desk queries in universities
- **Customization**: Industry-specific solutions with existing infrastructure integration

#### Implementation Characteristics
- **High Precision**: Real-time navigation with submeter accuracy potential
- **Infrastructure**: QR code and digital map setup required
- **Integration**: Works with existing building infrastructure
- **Scalability**: Suitable for large institutional deployments

#### Current Limitations
- **Setup Requirements**: Resource-intensive QR code and map deployment
- **Maintenance**: Ongoing digital map updates needed
- **Pricing**: Custom quotes required, not publicly disclosed
- **Time Investment**: Initial setup can be time-consuming

## ARway Platform

### No-Code AR Navigation Solution

ARway offers a no-code platform for AR indoor navigation launched in 2024, emphasizing ease of deployment.

#### Key Features
- **Launch**: 2024 with no-code platform approach
- **Positioning**: Visual markers (logos, QR codes) for submeter precision
- **Infrastructure**: No additional hardware required
- **Customization**: White-label solutions with real-time map editing

#### Implementation Characteristics
- **Easy Setup**: No-code deployment for non-technical users
- **High Accuracy**: Submeter precision positioning
- **Low Hardware Costs**: Eliminates additional hardware requirements
- **Branding**: Customizable for organizational branding

#### Current Limitations
- **Initial Mapping**: Requires upfront mapping and marker placement
- **Setup Effort**: Despite no-code approach, initial configuration needed
- **Pricing**: Contact-based pricing, not publicly available
- **Market Maturity**: Recent launch may limit proven track record

## INDOAR by ViewAR

### Enterprise AR Navigation with Digital Twins

INDOAR integrates with Matterport digital twins for immersive AR navigation experiences in museums, retail, and universities.

#### Key Features
- **Digital Twin Integration**: Matterport compatibility for detailed 3D environments
- **Content Overlay**: Support for videos, 3D objects, and rich media
- **Target Markets**: Museums, retail spaces, universities, hospitals
- **Immersive Experience**: Advanced AR content beyond basic navigation

#### Implementation Characteristics
- **Rich Content**: Supports multimedia content integration
- **Digital Twin Dependency**: Requires detailed 3D environment models
- **Professional Implementation**: Suitable for high-end installations
- **Educational Focus**: Optimized for campus tours and facility navigation

#### Current Limitations
- **High Costs**: Estimated $10,000–$300,000+ for implementation
- **Resource Intensive**: Digital twin creation requires significant investment
- **Complex Setup**: Professional implementation and maintenance required
- **Scalability**: Cost barriers for smaller organizations

# Technology Comparison and Challenges

## Current AR Navigation Technology Limitations

### Positioning Accuracy Challenges
- **BLE Beacons**: 3–5 m accuracy suitable for larger areas but insufficient for precise small-space navigation
- **VPS (Visual Positioning System)**: Achieves submeter precision but requires pre-scanned environments and is affected by environmental changes
- **Inertial Navigation**: Suffers from drift over time, reducing long-term reliability
- **QR Code Systems**: Accurate at scan points but requires physical placement and maintenance

### Hardware and Infrastructure Dependencies
- **Beacon Systems**: Require installation and maintenance with costs of $10–20 per beacon
- **Pre-mapping Requirements**: VPS and digital twin systems need extensive upfront mapping
- **Device Compatibility**: ARKit (iOS-only) and ARCore (Android-only) limit cross-platform deployment
- **Network Dependencies**: Many systems require continuous internet connectivity

### Battery and Performance Challenges
- **High Power Consumption**: AR applications heavily drain batteries due to camera and sensor usage
- **Computational Load**: Real-time AR processing requires significant device resources
- **Frame Rate Maintenance**: Maintaining 20-25 fps while processing AR overlays
- **Multi-threading**: Complex parallel processing requirements for real-time performance

### User Experience and Accessibility Issues
- **Elderly User Challenges**: Complex AR interfaces may be difficult for users with cognitive impairments
- **Visual Impairment**: Limited solutions for visually impaired users
- **Learning Curve**: Technical expertise required for system setup and maintenance
- **Environmental Sensitivity**: Lighting conditions significantly affect AR performance

### Scalability and Cost Barriers
- **High Implementation Costs**: BIM models and digital twins require significant investment
- **Maintenance Overhead**: Ongoing map updates and hardware maintenance
- **Professional Requirements**: Need for specialized expertise in setup and deployment
- **Limited Coverage**: Most commercial solutions available only in select locations

### Data Privacy and Security Concerns
- **Location Data Collection**: Privacy concerns with continuous location tracking
- **Server Dependencies**: Risk of data exposure through network communications
- **User Consent**: Need for transparent data handling policies
- **Anonymization**: Requirements for secure location data processing
