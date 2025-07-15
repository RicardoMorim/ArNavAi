# State-of-the-Art Report on Indoor Navigation Using Augmented Reality

This report provides a comprehensive state-of-the-art analysis of indoor navigation systems using Augmented Reality (AR), designed to guide users within buildings such as universities or hospitals, similar to Google Live View but tailored for indoor environments. The system leverages the user’s camera to display navigation directions and incorporates AI-driven verbal instructions. The report is structured to cover existing applications, academic contributions, current limitations, technologies used, and references, adhering to an academic tone suitable for a university research project.

## 1. Existing Applications (Commercial & Open Source)

Indoor navigation with AR has progressed with several commercial and open-source solutions, each offering unique features and facing specific limitations. Below is a detailed overview of the most relevant applications and platforms.

### Commercial Applications

- **Google Maps Indoor Live View**
    - **Description**: Launched in March 2021, Google Maps’ Indoor Live View uses AR to overlay navigation directions on the camera feed for select indoor locations, such as airports, shopping malls, and transit stations. Notable expansions include Sydney Airport (November 2023) and Japan transit stations (July 2021) ([google](https://support.google.com/maps/answer/9332056); [cnbc article](https://www.cnbc.com/2021/03/30/google-maps-launches-augmented-reality-directions-for-indoor-spaces.html)).
    - **Cons**: Limited to specific locations (e.g., airports, malls), requires internet connectivity, and may not cover all university or hospital buildings.
    - **Pricing**: Free for users; businesses may need to partner with Google for map inclusion, with pricing undisclosed.
    - **Target Use Cases**: Public spaces like airports, malls, and transit hubs, with potential for expansion to educational and healthcare settings.

- **Navigine**
    - **Description**: Provides AR-based indoor navigation using QR codes for initial positioning and digital maps for real-time guidance, suitable for retail, museums, universities, and hospitals ([navigine](https://navigine.com/ar-indoor-navigation/)). It reported a 45% reduction in information desk queries in university settings.
    - **Pros**: High precision, real-time navigation, customizable for various industries, and integrates with existing infrastructure.
    - **Cons**: Requires setup of QR codes and digital maps, which can be resource-intensive and time-consuming.
    - **Pricing**: Not publicly specified; requires contacting Navigine for custom quotes.
    - **Target Use Cases**: University classroom navigation, hospital patient guidance, and large retail environments.

- **ARway**
    - **Description**: A no-code platform for AR indoor navigation, using visual markers (e.g., logos, QR codes) for submeter precision without additional hardware, launched in 2024 ([arway](https://arway.ai/)). Supports white-label solutions and real-time map editing.
    - **Pros**: Easy setup, no hardware costs, high accuracy, and customizable for branding.
    - **Cons**: Requires initial mapping and marker placement, which may involve setup effort.
    - **Pricing**: Contact-based pricing, not publicly disclosed.
    - **Target Use Cases**: Universities, hospitals, and retail spaces, emphasizing low operational costs.

- **INDOAR by ViewAR**
    - **Description**: Integrates with Matterport digital twins for AR navigation, offering immersive experiences with content overlays (e.g., videos, 3D objects) for museums, retail, and universities ([viewar.com/products/indoar/](https://viewar.com/products/indoar/)).
    - **Pros**: Rich content integration, supports digital twins, and suitable for educational and healthcare environments.
    - **Cons**: Creating digital twins is resource-intensive, potentially increasing costs.
    - **Pricing**: Custom pricing based on project scope, but it is generally high ([viewar](https://viewar.com/blog/better-orientation-on-campus-with-augmented-reality-indoor-navigation)).
    - **Target Use Cases**: Campus tours, hospital facility navigation, and museum wayfinding.

### Open-Source Projects

- **ar-indoor-navigation by rcj9719**
    - **Description**: A GitHub project using ARCore for indoor navigation, focusing on customizable AR experiences ([github](https://github.com/rcj9719/ar-indoor-navigation)).
    - **Pros**: Free and open-source.
    - **Cons**: No documentation.
    - **Target Use Cases**: University campuses and small-scale indoor environments for research purposes.

- **Indoor-Navigation-AR by sujink1999**
    - **Description**: Another GitHub project leveraging ARCore and Sceneform for indoor navigation, targeting specific indoor scenarios ([github](https://github.com/sujink1999/Indoor-Navigation-AR)).
    - **Pros**: Free and adaptable for custom environments.
    - **Cons**: No documentation.
    - **Target Use Cases**: Experimental navigation in controlled settings like labs or campuses.

- **Campus-Navigation-System by zhouhao1011-oss**
    - **Description**: An ARCore-based system tested at the University of Shanghai, offering indoor and outdoor navigation with user feedback indicating 81% preference for indoor use ([github](https://github.com/zhouhao1011-oss/Campus-Navigation-System)).
    - **Pros**: Proven in real-world settings, open-source, and high user satisfaction.
    - **Cons**: Limited to specific test environments, requires ARCore-compatible devices.
    - **Target Use Cases**: University campuses, with potential for hospital adaptation.
    - **Created in with an academic paper**: [Academic Paper](https://www.mdpi.com/2076-3417/11/16/7515)

## 2. Academic Contributions

Recent peer-reviewed research has advanced AR indoor navigation, particularly for complex environments like universities and hospitals. Below are key contributions, including technologies, results, and challenges.

- **AR Platform for Indoor Navigation: New Potential Approach Extensible to Older People with Cognitive Impairment** ([mdpi](https://www.mdpi.com/2673-7426/4/3/87), 2024)
    - **Focus**: Developed for elderly users with Mild Cognitive Impairment (MCI) to reduce caregiver workload and improve safety in indoor settings.
    - **Technologies Used**: Unity Vuforia Platform, Matterport Capture (v2.31.3) for 3D digital twins, NavMesh algorithm for pathfinding, and smartphones (e.g., Xiaomi Redmi Note 11 Pro 5G).
    - **Key Results**: Tested in University of Reggio Calabria labs (7 staff, 20 replications), achieving destinations with 2% error and model error of ~10 cm. User evaluation scores: Functionality (4.86/5), Usability (4.71/5), Utility (4.57/5). Future plans include MCI patient testing in nursing homes and multi-story building support.
    - **Challenges**: Limited statistical analysis for MCI patients, requires further real-world testing with ethical approvals.

    - **Flow**: 
    >![AR Platform Flow](./ARPlatformFlow.jpeg)
    - **Technology Comparison**: 
    >![AR Platform Technology Comparison](./ArPlatformTecComp.jpeg)
    - **Design**: 
    >![AR Platform Design](./ARPlatformDesign.jpeg)


- **ARBIN: Augmented Reality-Based Indoor Navigation System** ([mdpi](https://www.mdpi.com/1424-8220/20/20/5890), 2020)
    - **Focus**: Navigation in large buildings (hospitals, airports, train stations), addressing limitations of 2D maps.
    - **Technologies Used**: ARKit, Unity, Lbeacons for positioning, smartphones (e.g., Samsung Galaxy S10e, Sony Xperia XZ Premium).
    - **Key Results**: In-house tests (250 m², 10 Lbeacons, 3 floors) showed 92.5% (37/40) test cases with correct directional indicators. Field trials at National Taiwan University Hospital YunLin Branch (1800 m², 35 Lbeacons, 2 floors) achieved 97% (35/36) “moderate” user feedback, with 3–5 m accuracy.
    - **Challenges**: Accuracy depends on beacon placement, high battery consumption, and limited multi-story testing.

    - **Architecture Image**: 
    >![ARBIN Architecture](./ARBINArchitecture.jpeg)

- **An Indoor Navigation Methodology for Mobile Devices by Integrating Augmented Reality and Semantic Web** ([mdpi](https://www.mdpi.com/1424-8220/21/16/5435), 2021)
    - **Focus**: University building navigation with platform-independent data management using Semantic Web.
    - **Technologies Used**: Unity 3D, AR Foundation, Semantic Web (ontology, RDF, SPARQL), QR codes, ZXing library.
    - **Key Results**: Evaluated in two scenarios: University Building (679 m², 93 nodes, 96.8% QR scan accuracy, 3.82 m average offset) and Cinvestav Building (1600 m², 109 nodes, 100% QR scan accuracy, 1.23 m average offset). Navigation time was faster in 3/6 tasks, with user feedback averaging 4–5 on Likert scales.
    - **Challenges**: Illumination dependency for AR, high battery drain, and server connection required for knowledge base access.

      - **Components Image**: 
      >![Indoor Navigation Components](./SemanticWeb.jpeg)
      - **Methodology Image**:
      >![Indoor Navigation Methodology](./SemanticWebMethodology.jpeg)
      - **Ontology Image**: 
      >![Semantic Web Ontology](./SemanticWebOntology.jpeg)
      - **Implementation Image**: 
      >![Semantic Web Implementation](./SemanticWebImpl.jpeg)


- **A BIM and AR-based Indoor Navigation System for Pedestrians on Smartphones** ([sciencedirect](https://www.sciencedirect.com/science/article/pii/S1226798824051511), 2024)
    - **Focus**: Cost-effective pedestrian navigation using BIM models for indoor environments.
    - **Technologies Used**: BIM, AR, inertial navigation, IARA algorithm for path planning.
    - **Key Results**: System maps 3D model space to 2D, tested in specific scenarios, demonstrating stability and meeting pedestrian needs. Quantitative results were not detailed in the abstract.
    - **Challenges**: High implementation costs for BIM models, potential accuracy degradation with inertial navigation.
    - **Modules Image**: 
    >![BIM AR Navigation](./bim%20and%20ar.jpeg)
    - **Algorithm Comparison Image**: 
    >![BIM AR Algorithm Comparison](./BimArAlgoComp.jpeg)

- **Mobile AR Navigation for Large Indoor Environments** ([mdpi](https://www.mdpi.com/1424-8220/16/1/17), 2016)
    - **Focus**: Hybrid tracking system for real-time 6-DOF pose estimation in large indoor spaces like airports.
    - **Technologies Used**: Android platform (Samsung Note 2014 Edition with Exynos 5 Octa), hybrid tracking combining 2D visual feature tracking, adapted visual SLAM, and IMU fallback mechanisms. Metaio SDK for SLAM implementation with Matlab Calibration Toolbox for sensor calibration.
    - **Key Results**: Achieved 20-25 fps during active tracking with centimeter-level accuracy. Multi-threaded architecture with parallel processing for camera flow and feature matching. Real-world validation at Vienna International Airport demonstrated robust performance.
    - **Challenges**: Computational constraints for real-time processing on mobile devices, sensor fusion complexity, and performance variation across different lighting conditions.
    - **Developed Packages Image**: 
    >![HyMoTrack](./Packages%20TryMoTrack.jpeg)
    - **Modules Image**: 
    >![HyMoTrack Modules](./TryMoTrackModules.jpeg)
    - **Tracking Image**: 
    >![HyMoTrack Tracking](./TryMoTrackTrackingMethods.jpeg)

- **Combining visual natural markers and IMU for improved AR based indoor navigation** ([sciencedirect](https://www.sciencedirect.com/science/article/abs/pii/S1474034615001081), 2015)
    - **Focus**: Hybrid navigation combining visual natural markers and IMU for improved accuracy in facility maintenance settings.
    - **Technologies Used**: Visual natural markers, Inertial Measurement Unit (IMU), AR rendering.
    - **Key Results**: Improved positioning accuracy in poor lighting conditions compared to marker-only systems, tested in controlled environments.
    - **Challenges**: Marker detection issues in low light, IMU calibration requirements.

- **Indoor navigation for visually impaired using AR markers** ([ieee](https://ieeexplore.ieee.org/abstract/document/8053383), 2017)
    - **Focus**: AR navigation system for visually impaired users, using AR markers for positioning.
    - **Technologies Used**: AR markers, smartphones, audio-based guidance.
    - **Key Results**: Enhanced accessibility for visually impaired users, with qualitative improvements in navigation independence (specific quantitative results not publicly available).
    - **Challenges**: Requires precise marker placement, limited testing scope, and need for audio/haptic integration.

These studies demonstrate high accuracy potential but highlight ongoing challenges in accessibility and real-world deployment.

## 3. Current Limitations and Open Challenges

Despite advancements, AR indoor navigation faces several technical and social challenges:

- **Positioning Accuracy**:
    - BLE beacons offer 3–5 m accuracy, suitable for larger areas but insufficient for precise navigation in small spaces ([mobidev](https://mobidev.biz/blog/augmented-reality-indoor-navigation-app-development)).
    - VPS achieves submeter precision but requires pre-scanned environments, with accuracy affected by environmental changes (e.g., remodeling).
    - Inertial navigation suffers from drift over time, reducing reliability ([mdpi](https://www.mdpi.com/1424-8220/21/16/5435)).
    - IMU improves low-light accuracy but requires calibration ([sciencedirect](https://www.sciencedirect.com/science/article/abs/pii/S1474034615001081)).

- **Hardware Dependency**:
    - Systems using BLE beacons require installation and maintenance, increasing costs ($10–20 per beacon) ([griddynamics](https://griddynamics.com/blog/ar-based-indoor-navigation)).
    - QR code and AR marker systems avoid hardware costs but need physical placement, which can be labor-intensive ([ieee](https://ieeexplore.ieee.org/abstract/document/8053383)).

- **Battery Consumption**:
    - AR applications rely heavily on cameras and sensors, leading to significant battery drain, noted as a major limitation ([mdpi](https://www.mdpi.com/1424-8220/20/20/5890)). Optimization techniques are under exploration but remain a challenge.

- **User Acceptance and Accessibility**:
    - Elderly users and those with disabilities may find AR interfaces complex, requiring simplified designs and audio guidance ([mdpi](https://www.mdpi.com/2673-7426/4/3/87)).
    - Accessibility for visually impaired users is underexplored, with AR markers and audio guidance showing promise ([ieee](https://ieeexplore.ieee.org/abstract/document/8053383)).

- **Environmental Factors**:
    - Lighting conditions affect AR performance, with shadows and low light causing positioning errors (average offset 1.23–3.82 m) ([mdpi](https://www.mdpi.com/1424-8220/21/16/5435); [sciencedirect](https://www.sciencedirect.com/science/article/abs/pii/S1474034615001081)).
    - Environmental changes (e.g., furniture movement, renovations) require frequent map updates, adding maintenance costs.

- **Data Privacy**:
    - Collecting location data raises privacy concerns, necessitating anonymization and secure protocols ([navigine](https://navigine.com/ar-indoor-navigation/)).

- **Scalability and Cost**:
    - High setup costs for BIM models or digital twins and ongoing maintenance for beacons or VPS limit adoption in smaller institutions ([sciencedirect](https://www.sciencedirect.com/science/article/pii/S1226798824051511)).

These challenges underscore the need for cost-effective, user-friendly solutions with robust accuracy and minimal maintenance.

## 4. Technologies Used

The following table compares key technologies used in AR indoor navigation, highlighting their advantages and tradeoffs:

| **Category**    | **Technology**                               | **Description**                                                 | **Advantages**                                    | **Tradeoffs**                                            |
|-----------------|----------------------------------------------|-----------------------------------------------------------------|---------------------------------------------------|----------------------------------------------------------|
| **AR SDKs**     | ARKit                                        | Apple’s AR framework for iOS devices.                           | Native iOS integration, optimized performance.    | iOS-only, limited cross-platform compatibility.          |
|                 | ARCore                                       | Google’s AR framework for Android devices.                      | Wide Android device support, robust features.     | Android-only, requires compatible hardware.              |
|                 | Unity AR Foundation                          | Cross-platform AR SDK supporting ARKit/ARCore.                  | Cross-platform, flexible for developers.          | Requires Unity expertise, higher setup time.             |
| **Mapping**     | Visual Positioning System (VPS)              | Matches camera feed with pre-scanned data for positioning.      | Sub-meter accuracy, no hardware needed.           | Requires pre-scanned environments, sensitive to changes. |
|                 | Simultaneous Localization and Mapping (SLAM) | Real-time mapping using sensors and camera.                     | No pre-mapping required, adaptable to changes.    | Computationally intensive, variable accuracy.            |
|                 | Building Information Modeling (BIM)          | Uses detailed 3D building models for navigation.                | Rich spatial data, supports semantic navigation.  | High setup costs, requires professional modeling.        |
|                 | Cloud Anchors                                | Cloud-based anchors for shared AR experiences.                  | Enables multi-user AR, persistent positioning.    | Requires internet, potential latency issues.             |
| **Positioning** | QR Codes                                     | Printed codes for initial positioning.                          | Low cost, no hardware needed, simple setup.       | Requires physical placement, scanning at points.         |
|                 | BLE Beacons                                  | Bluetooth Low Energy for 3–5 m accuracy positioning.            | Moderate accuracy, uses existing infrastructure.  | Hardware installation, maintenance costs.                |
|                 | Wi-Fi Triangulation                          | Uses Wi-Fi signals for positioning (5–15 m accuracy).           | Leverages existing Wi-Fi networks.                | Lower accuracy, affected by interference.                |
|                 | Inertial Navigation                          | Tracks movement using accelerometers/gyroscopes.                | Works offline, no external infrastructure.        | Accuracy degrades over time due to drift.                |
| **Rendering**   | Unity                                        | Game engine for AR/VR development, supports multiple platforms. | Extensive tools, large community, cross-platform. | Steeper learning curve, resource-intensive.              |
|                 | Unreal Engine                                | High-fidelity graphics engine for AR experiences.               | Superior rendering quality, advanced features.    | High complexity, resource-heavy for mobile.              |
|                 | WebAR                                        | Browser-based AR using WebXR standards.                         | No app download, device-agnostic.                 | Limited features, performance varies by browser.         |

### Summary Table of Challenges and Technology Solutions

| **Challenge**                 | **Technologies Addressing It**               | **How It Helps**                                                 | **Limitations**                                                            |
|-------------------------------|----------------------------------------------|------------------------------------------------------------------|----------------------------------------------------------------------------|
| Positioning Accuracy          | VPS, SLAM, BLE Beacons, IMU                  | VPS/SLAM offer sub-meter precision; BLE provides 3–5 m accuracy; IMU improves low-light accuracy. | VPS needs pre-scans; SLAM is computationally heavy; BLE and IMU require hardware/setup. |
| Hardware Dependency           | QR Codes, VPS, AR Markers                    | QR codes, AR markers, and VPS eliminate hardware needs.          | QR codes/AR markers need placement; VPS requires pre-mapping.              |
| Battery Consumption           | Optimized SDKs (ARKit, ARCore), WebAR        | SDKs optimize rendering; WebAR reduces app load.                 | Still high compared to non-AR apps.                                        |
| User Acceptance/Accessibility | Unity (for audio/haptic interfaces), WebAR, AR Markers | Unity supports custom UX; WebAR is accessible; AR markers aid visually impaired. | Limited testing with elderly/disabled users.                               |
| Environmental Factors         | SLAM, IMU, Cloud Anchors                     | SLAM adapts to changes; IMU aids low light; Cloud Anchors persist. | SLAM needs optimization; IMU requires calibration; Cloud Anchors need internet. |
| Data Privacy                  | Local Processing (SLAM, Inertial Navigation) | Reduces data transmission to servers.                            | Local processing increases device load.                                    |
| Scalability and Cost          | QR Codes, WebAR                              | Low-cost solutions, minimal infrastructure.                      | QR codes need physical setup; WebAR lacks advanced features.               |

## 5. Key Takeaways for App Development

To support coding your AR indoor navigation app, the following takeaways are derived:
- **Recommended Technologies**: Use Unity with AR Foundation for cross-platform support, ARCore for Android, QR codes for low-cost positioning, and IMU for accuracy in poor lighting conditions.
- **Prioritized Challenges**: Focus on improving positioning accuracy (combine VPS and IMU), enhancing accessibility (audio for visually impaired users), and optimizing battery consumption (use WebAR or efficient SDKs).
- **Implementation Steps**:
  - **Setup**: Install Unity 2020+, ARCore SDK, and ZXing library for QR code scanning.
  - **Positioning**: Place QR codes at key waypoints; integrate IMU via ARCore/ARKit for low-light accuracy.
  - **Accessibility**: Implement AI-driven verbal instructions (e.g., Google Text-to-Speech) and AR markers for visually impaired users.
  - **Testing**: Validate in university/hospital settings, focusing on lighting conditions and user feedback.

## 6. References and Sources

- Google Maps Indoor Live View: [https://www.support.google.com/maps/answer/9332056], [https://www.cnbc.com/2021/03/30/google-maps-launches-augmented-reality-directions-for-indoor-spaces.html]
- Navigine AR Indoor Navigation: [https://www.navigine.com/ar-indoor-navigation/]
- ARway Platform: [https://www.arway.ai/]
- INDOAR by ViewAR: [https://www.viewar.com/products/indoar/], [https://www.viewar.com/blog/better-orientation-on-campus-with-augmented-reality-indoor-navigation]
- GitHub Open-Source Projects: [https://www.github.com/topics/indoor-navigation], [https://www.github.com/rcj9719/ar-indoor-navigation], [https://www.github.com/sujink1999/Indoor-Navigation-AR], [https://www.github.com/zhouhao1011-oss/Campus-Navigation-System]
- Academic Papers:
    - AR Platform for Older People: [https://www.mdpi.com/2673-7426/4/3/87]
    - ARBIN System: [https://www.mdpi.com/1424-8220/20/20/5890]
    - AR and Semantic Web: [https://www.mdpi.com/1424-8220/21/16/5435]
    - BIM and AR Navigation: [https://www.sciencedirect.com/science/article/pii/S1226798824051511]
    - Mobile AR Navigation: [https://www.mdpi.com/1424-8220/16/1/17]
    - Combining Visual Markers and IMU: [https://www.sciencedirect.com/science/article/abs/pii/S1474034615001081]
    - AR for Visually Impaired: [https://www.ieeexplore.ieee.org/abstract/document/8053383]
- Industry Insights: [https://www.mobidev.biz/blog/augmented-reality-indoor-navigation-app-development], [https://www.griddynamics.com/blog/ar-based-indoor-navigation], [https://www.insidernavigation.com/ar-indoor-navigation/]


## 7. Conclusion

AR indoor navigation systems, inspired by Google Live View, show significant promise for guiding users in complex environments like universities and hospitals. Commercial solutions like Google Maps Indoor Live View, Navigine, ARway, and INDOAR offer robust features, while open-source projects provide customizable alternatives for research. Academic studies demonstrate high accuracy but highlight challenges like positioning errors, battery drain, and accessibility for elderly or disabled users. Technologies such as ARKit, ARCore, VPS, and BIM are central to these systems, each with tradeoffs in accuracy, cost, and scalability. Addressing these challenges through optimized algorithms, user-friendly interfaces, and cost-effective mapping will be critical for widespread adoption in educational and healthcare settings.

- Main tech stack:
> It will use Unity AR Foundation for cross-platform support. It will automatically handle ARCore and ARKit integration.

- Positioning:
> The primary guidance system will be VPS (Visual Positioning System), with QR code waypoints for position restoration. This combination allows for sub-meter accuracy while minimizing hardware costs.

- Tracking:
> For tracking, Visual SLAM will be used, with the usage of a multi-threaded architecture to ensure smooth performance on mobile devices. ARCore/ARKit will handle basic motion estimation.

- Interface Design:
> The interface will be designed with AR overlay for directional arrows, Audio guidance for accessibility, and a 2D map backup for overview.
