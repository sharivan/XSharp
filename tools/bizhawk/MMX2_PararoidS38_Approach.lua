-- Controller inputs from the initialized Morph Moth checkpoint to each encounter.
local approach = {}

function approach.new(checkpoint)
  assert(checkpoint == 1 or checkpoint == 3, "Expected a Pararoid checkpoint (1 or 3)")
  local descended = false
  return function(frame, x, y)
    local pad = {Y=frame%15<4}
    if checkpoint == 1 then
      pad.Y = frame%22<10
      pad.Right = x < 2890
      return pad
    end

    -- Checkpoint 3 starts above the room. Reach the ladder on the left
    -- before walking right through the lower corridor into the arena.
    if y >= 1864 then descended = true end
    if descended then
      pad.Right = x < 4070
      pad.B = pad.Right and frame%60<24
    elseif x > 3391 then
      pad.Left = true
      pad.B = x > 3440 and frame%46<30
    elseif x < 3377 then
      pad.Right = true
    else
      pad.Down = true
    end
    return pad
  end
end

return approach
