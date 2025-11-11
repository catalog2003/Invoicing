angular.module('Invoicing').directive('party', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/PartyModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openPartyModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentParty = model ? angular.copy(model) : {};
                $('#PartyDetailsModal').modal('show');
            };

            // Save
            $scope.PartySave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateParty/' + $scope.currentParty.id
                    : '/Master/CreateParty';

                $http.post(url, $scope.currentParty).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Party Added');
                        $scope.onSuccess();
                        $('#PartyDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add party');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openPartyModal(data);
                };
            }
        }
    };
});
