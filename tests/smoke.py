import json
from urllib.request import Request, urlopen
from urllib.error import HTTPError

BASE = 'http://localhost:5000/api/flights'
def request(path='', method='GET', data=None):
    payload = json.dumps(data).encode() if data is not None else None
    req = Request(BASE + path, data=payload, method=method, headers={'Content-Type':'application/json'})
    try:
        with urlopen(req, timeout=10) as response:
            body = response.read()
            return response.status, json.loads(body) if body else None
    except HTTPError as exc:
        return exc.code, None

flight = dict(flightNumber='DEMO-123', sourceCity='Hyderabad', destinationCity='Mangaluru',
              departureTime='2027-01-01T12:00:00', price=4500, availableSeats=50)
assert request(method='POST', data={**flight, 'price': -1})[0] == 400
status, created = request(method='POST', data=flight)
assert status == 201
identifier = created['flightId']
assert request('/'+str(identifier))[1]['flightNumber'] == 'DEMO-123'
assert request(method='PUT', data={**flight, 'flightId':identifier, 'availableSeats':25})[0] == 204
assert request('/'+str(identifier))[1]['availableSeats'] == 25
assert request('/'+str(identifier), method='DELETE')[0] == 204
assert request('/'+str(identifier))[0] == 404
print('Flight API smoke test passed')
