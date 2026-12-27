import Foundation

@MainActor
final class AppContainer {

    let configuration: AppConfiguration
    let appState: AppState
    let httpClient: any HTTPClient
    let requestBuilder: APIRequestBuilder
    let jsonSerializer: JSONSerializer
    let apiClient: APIClient

    init(
        configuration: AppConfiguration,
        httpClient: any HTTPClient = URLSessionHTTPClient()
    ) {
        let serializer = JSONSerializer()

        let requestBuilder = APIRequestBuilder(
            baseURL: configuration.apiBaseURL
        )

        self.configuration = configuration
        self.appState = AppState()
        self.httpClient = httpClient
        self.requestBuilder = requestBuilder
        self.jsonSerializer = serializer

        self.apiClient = APIClient(
            httpClient: httpClient,
            requestBuilder: requestBuilder,
            serializer: serializer,
            errorMapper: APIErrorMapper(
                serializer: serializer
            )
        )
    }
}
