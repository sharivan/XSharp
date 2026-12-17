function EnableFortressBlend()
    engine.fire_input("fortress_blend", "StartBlend")
end

function DisableFortressBlend()
    engine.fire_input("fortress_blend", "StopBlend")
end
