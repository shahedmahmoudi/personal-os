import Testing
@testable import PersonalOS

@MainActor
struct AppStateTests {

    @Test
    func demoModeShouldBeDisabledByDefault() {
        let state = AppState()

        #expect(!state.isDemoMode)
    }

    @Test
    func demoModeShouldBeEnabled() {
        let state = AppState()

        state.setDemoMode(true)

        #expect(state.isDemoMode)
    }

    @Test
    func demoModeShouldBeDisabled() {
        let state = AppState()

        state.setDemoMode(true)
        state.setDemoMode(false)

        #expect(!state.isDemoMode)
    }
}