import Foundation

@MainActor
final class AppContainer {

    let configuration: AppConfiguration
    let appState: AppState

    init(configuration: AppConfiguration) {
        self.configuration = configuration
        self.appState = AppState()
    }
}