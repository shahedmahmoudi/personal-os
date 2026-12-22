import SwiftUI

@main
struct PersonalOSApp: App {

    private let container: AppContainer

    init() {
        let configuration = AppConfiguration(
            apiBaseURL: URL(
                string: "http://localhost:5151"
            )!
        )

        container = AppContainer(
            configuration: configuration
        )
    }

    var body: some Scene {
        WindowGroup {
            ContentView()
                .environment(container.appState)
        }
    }
}