function CreateFirstGroup()
    engine.fire_input("airport_circuit", "StartPath")
end

function RemoveFirstGroup()
    engine.fire_input("airport_circuit", "StopPath")
end

function CreateSecondGroup()
    engine.fire_input("airport_lifts", "StartPath")
end

function RemoveSecondGroup()
    engine.fire_input("airport_lifts", "StopPath")
end
