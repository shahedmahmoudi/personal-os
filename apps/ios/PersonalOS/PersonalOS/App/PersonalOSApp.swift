import SwiftUI

@main
struct PersonalOSApp: App {

    private let container: AppContainer?

    init() {
        do {
            let configuration = try AppConfiguration.load()

            container = AppContainer(
                configuration: configuration
            )
        } catch {
            container = nil
        }
    }

    var body: some Scene {
        WindowGroup {
            if let container {
                ContentView()
                    .environment(container.appState)
            } else {
                ContentUnavailableView(
                    "Configuration Error",
                    systemImage: "exclamationmark.triangle",
                    description: Text(
                        "The API configuration is missing or invalid."
                    )
                )
            }
        }
    }
}
