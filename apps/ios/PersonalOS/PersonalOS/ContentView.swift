import SwiftUI

struct ContentView: View {

    @State private var router = AppRouter()

    var body: some View {
        NavigationStack(path: $router.path) {
            List {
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
                    Text("Settings")
                        .navigationTitle("Settings")
                }
            }
        }
    }
}

#Preview {
    ContentView()
}