-- The operator waiting for its second number stays checked, dark, so it's plain
-- which one applies; = is the default, and stays the only accent.

local keys = {
  ["+"] = "add", ["−"] = "subtract", ["×"] = "multiply", ["÷"] = "divide", ["="] = "equals",
  ["."] = "point", ["±"] = "sign", ["%"] = "percent", ["C"] = "clear",
}

local function press(app, presses)
  for key in presses:gmatch("%S+") do
    app:press(keys[key] or ("d" .. key))
  end
end

local operators = { "add", "subtract", "multiply", "divide" }

local function checkedOperators(app)
  local found = {}
  for _, name in ipairs(operators) do
    if app:checked(name) then found[#found + 1] = name end
  end
  return table.concat(found, " ")
end

test.case("No operator is checked at first", function(app)
  test.equal(checkedOperators(app), "")
end)

test.case("An operator stays checked while it waits", function(app)
  press(app, "2 +")
  test.equal(checkedOperators(app), "add")
end)

test.case("Changing the operator moves the check", function(app)
  press(app, "2 + ×")
  test.equal(checkedOperators(app), "multiply")
end)

test.case("The next digit unchecks it", function(app)
  press(app, "2 + 3")
  test.equal(checkedOperators(app), "")
end)

test.case("Chaining checks the next operator", function(app)
  press(app, "2 + 3 −")
  test.equal(checkedOperators(app), "subtract")
  test.equal(app:text("display"), "5")
end)

test.case("= unchecks it", function(app)
  press(app, "5 + =")
  test.equal(checkedOperators(app), "")
end)

test.case("C unchecks it", function(app)
  press(app, "2 × C")
  test.equal(checkedOperators(app), "")
end)

test.case("An error unchecks it", function(app)
  -- × after ÷ 0 works out the division first, which fails.
  press(app, "5 ÷ 0 ×")
  test.equal(app:text("display"), "Error")
  test.equal(checkedOperators(app), "")
end)
