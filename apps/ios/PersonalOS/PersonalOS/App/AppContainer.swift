import Foundation

@MainActor
final class AppContainer {

    let configuration: AppConfiguration
    let appState: AppState
    let httpClient: any HTTPClient
    let requestBuilder: APIRequestBuilder
    let jsonSerializer: JSONSerializer

    init(
        configuration: AppConfiguration,
        httpClient: any HTTPClient = URLSessionHTTPClient()
    ) {
        self.configuration = configuration
        self.appState = AppState()
        self.httpClient = httpClient

        self.requestBuilder = APIRequestBuilder(
            baseURL: configuration.apiBaseURL
        )

        self.jsonSerializer = JSONSerializer()
    }
}