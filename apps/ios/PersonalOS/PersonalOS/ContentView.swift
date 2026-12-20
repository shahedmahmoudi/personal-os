import SwiftUI

struct ContentView: View {

    @State private var router = AppRouter()

    @Environment(AppState.self)
    private var appState

    var body: some View {
        NavigationStack(path: $router.path) {
            List {
                if appState.isDemoMode {
                    Label(
                        "Demo Mode Active",
                        systemImage: "info.circle"
                    )
                    .foregroundStyle(.orange)
                }

                Button("Daily Planner") {
                    router.navigate(to: .planner)
                }

                Button("Settings") {
                    router.navigate(to: .settings)
                }
            }
            .navigationTitle("Personal OS")
            .navigationDestination(for: AppRoute.self) { route in
                switch route {
                case .planner:
                    Text("Daily Planner")
                        .navigationTitle("Planner")

                case .settings:
                    SettingsView()
                }
            }
        }
    }
}

#Preview {
    ContentView()
        .environment(AppState())
}