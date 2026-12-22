import Foundation
import Testing
@testable import PersonalOS

@MainActor
struct AppContainerTests {

    @Test
    func containerShouldPreserveConfiguration() throws {
        let url = try #require(
            URL(string: "https://example.com")
        )

        let configuration = AppConfiguration(
            apiBaseURL: url
        )

        let container = AppContainer(
            configuration: configuration
        )

        #expect(container.configuration.apiBaseURL == url)
    }

    @Test
    func containerShouldInitializeAppState() throws {
        let url = try #require(
            URL(string: "https://example.com")
        )

        let container = AppContainer(
            configuration: AppConfiguration(
                apiBaseURL: url
            )
        )

        #expect(!container.appState.isDemoMode)
    }

    @Test
    func containerShouldReuseAppStateInstance() throws {
        let url = try #require(
            URL(string: "https://example.com")
        )

        let container = AppContainer(
            configuration: AppConfiguration(
                apiBaseURL: url
            )
        )

        let state = container.appState
        state.setDemoMode(true)

        #expect(container.appState === state)
        #expect(container.appState.isDemoMode)
    }
}