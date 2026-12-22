import Observation

@MainActor
@Observable
final class AppState {

    private(set) var isDemoMode = false

    func setDemoMode(_ enabled: Bool) {
        isDemoMode = enabled
    }
}