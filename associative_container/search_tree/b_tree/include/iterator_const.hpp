#pragma once
#include "b_tree.hpp"

template<typename tkey, typename tvalue>
class b_tree<tkey, tvalue>::iterator_const final
{

private:

    iterator _inner;

public:

    explicit iterator_const(
        std::stack<node *> const &path):
            _inner(path)
    {
        // TODO: ?!
    }

    iterator_const &operator++()
    {
        ++_inner;

        return *this;
    }

    iterator_const operator++(
        int)
    {
        auto this_copy = *this;
        ++*this;
        return this_copy;
    }

    bool operator==(
        iterator_const const &other) const
    {
        return !(*this != other);
    }

    bool operator!=(
        iterator_const const &other) const
    {
        return !(*this == other);
    }

    std::tuple<tkey, tvalue const &, size_t, size_t> operator*()
    {
        // TODO: unmock
        return std::make_tuple(tkey(), tvalue(), 0, 0);
    }

};