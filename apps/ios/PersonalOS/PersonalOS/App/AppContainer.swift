import Foundation

@MainActor
final class AppContainer {

    let configuration: AppConfiguration
    let appState: AppState
    let httpClient: any HTTPClient

    init(
        configuration: AppConfiguration,
        httpClient: any HTTPClient = URLSessionHTTPClient()
    ) {
        self.configuration = configuration
        self.appState = AppState()
        self.httpClient = httpClient
    }
}
