"""Named sample presets. Values are examples for the write-up."""

PRESETS = {
    'Treasure Map': 'Sample note for Treasure Map on Red Dead Redemption 2.',
    'Horse List': 'Sample note for Horse List on Red Dead Redemption 2.',
    'Money Notes': 'Sample note for Money Notes on Red Dead Redemption 2.',
}


def names():
    return list(PRESETS)


def get(name):
    return PRESETS[name]
